// --------------------------------------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
//  SPDX-License-Identifier: MIT
// -------------------------------------------------------------------------------------------------------------------- 

using log4net;
using SIT.Common.Interface;
using SIT.SBOMSigningVerification.Helpers;
using System;
using System.IO;
using System.Reflection;
using OperationType = SIT.SBOMSigningVerification.Enum.OperationType;
using SignatureHelper = SIT.SBOMSigningVerification.Helpers.SignatureHelper;

namespace SIT.Common
{
    public class SbomSigningValidation : ISbomSigningValidation
    {
        static readonly ILog Logger = LoggerFactory.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Performs SBOM signing or validation based on operation type.
        /// </summary>
        /// <param name="appSettings">Application settings containing signing configuration.</param>
        /// <param name="operationType">Operation type: "sign" or "validate".</param>
        /// <param name="bomFilePath">Path to the BOM file.</param>
        /// <param name="bomContent">Optional BOM content for signing (if not provided, reads from file).</param>
        /// <returns>
        /// For Sign operation: Returns the signed BOM content as string.
        /// For Validate operation: Returns validation result as string ("True" or "False").
        /// </returns>
        public string PerformSbomOperation(CommonAppSettings appSettings, string operationType, string bomFilePath, string bomContent)
        {
            // Create AppSettings object for SBOMSigning tool
            var sbomSigningAppSettings = new SBOMSigningVerification.AppSettings
            {
                BomFilePath = bomFilePath,
                Operation = (operationType.Equals("sign", StringComparison.OrdinalIgnoreCase) ? OperationType.Sign : OperationType.Validate),
                KeyVaultURI = appSettings.SbomSigning.KeyVaultURI,
                CertificateName = appSettings.SbomSigning.CertificateName,
                ClientId = appSettings.SbomSigning.ClientId,
                ClientSecret = appSettings.SbomSigning.ClientSecret,
                TenantId = appSettings.SbomSigning.TenantId,
                SBOMSignVerify = appSettings.SbomSigning.SBOMSignVerify,
                bomcontent = bomContent

            };

            var certificateHelper = new CertificateHelper(sbomSigningAppSettings);
            var signatureHelper = new SignatureHelper();
            var jsonFileHelper = new JsonFileHelper(sbomSigningAppSettings, certificateHelper, signatureHelper);

            if ((int)sbomSigningAppSettings.Operation == (int)OperationType.Sign)
            {
                string signedBom = jsonFileHelper.SignSBOMFile();
                return signedBom;
            }
            else if ((int)sbomSigningAppSettings.Operation == (int)OperationType.Validate)

            {
                (bool isValid, _) = jsonFileHelper.ReadSBOMFile(sbomSigningAppSettings.BomFilePath);
                return isValid.ToString();
            }

            return string.Empty;
        }

        /// <summary>
        /// Performs SBOM signing operation and returns the signed BOM content.
        /// </summary>
        /// <param name="appSettings">Application settings containing signing configuration.</param>
        /// <param name="operationType">Operation type (should be "sign").</param>
        /// <param name="bomFilePath">Path to the BOM file.</param>
        /// <param name="bomContent">Optional BOM content for signing.</param>
        /// <returns>Signed BOM content as string.</returns>
        public string PerformSbomSigning(CommonAppSettings appSettings, string operationType, string bomFilePath, string bomContent)
        {
            return PerformSbomOperation(appSettings, operationType, bomFilePath, bomContent);
        }

        /// <summary>
        /// Performs SBOM validation operation and returns the validation result.
        /// </summary>
        /// <param name="appSettings">Application settings containing signing configuration.</param>
        /// <param name="operationType">Operation type (should be "validate").</param>
        /// <param name="bomFilePath">Path to the BOM file.</param>
        /// <returns>True if validation succeeds; otherwise false.</returns>
        public bool PerformSbomSigningVerification(CommonAppSettings appSettings, string operationType, string bomFilePath)
        {
            string result = PerformSbomOperation(appSettings, operationType, bomFilePath, null);
            return bool.TryParse(result, out bool isValid) && isValid;
        }

        /// <summary>
        /// Validates SBOM signature and handles exit behavior based on IsSignVerifyRequired flag.
        /// This method encapsulates all validation logic including logging, error handling, and exit handling.
        /// </summary>
        /// <param name="appSettings">Application settings</param>
        /// <param name="bomFilePath">Path to BOM file</param>
        /// <param name="environmentHelper">Environment helper for exit handling</param>
        public void SigningVerification(CommonAppSettings appSettings, string bomFilePath, IEnvironmentHelper environmentHelper)
        {
            const int maxAttempts = 2;
            const int retryDelayMilliseconds = 5000;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    bool validationResult = PerformSbomSigningVerification(appSettings, "Validate", bomFilePath);

                    if (validationResult)
                    {
                        // Validation succeeded - continue
                        Logger.Info("SBOM Verified successfully.");
                    }
                    else
                    {
                        Logger.Error("SBOM signature verification failed ");
                        environmentHelper.CallEnvironmentExit(-1);
                    }

                    return;
                }
                catch (InvalidOperationException ex)
                {
                    if (attempt < maxAttempts)
                    {
                        Logger.Warn($"SBOM Verification attempt {attempt} failed. Retrying in {retryDelayMilliseconds / 1000} seconds...", ex);
                        System.Threading.Thread.Sleep(retryDelayMilliseconds);
                        continue;
                    }

                    Logger.Error("SBOM Verification failed: Authentication failed. Please rerun the pipeline.", ex);
                    environmentHelper.CallEnvironmentExit(-1);
                    return;
                }
                catch (FileNotFoundException ex)
                {
                    Logger.Error("SBOM Verification failed: BOM file not found.", ex);
                    environmentHelper.CallEnvironmentExit(-1);
                    return;
                }
                catch (ArgumentNullException ex)
                {
                    Logger.Error("SBOM Verification failed: Required argument was null.", ex);
                    environmentHelper.CallEnvironmentExit(-1);
                    return;
                }
            }
        }

        /// <summary>
        /// Validates the SBOM signature and returns the exact content that was verified.
        /// The file is read once; the returned content is the same content whose signature
        /// was verified, so the caller must consume it directly instead of re-reading the
        /// file from disk. This closes the TOCTOU window between verification and use.
        /// </summary>
        /// <param name="appSettings">Application settings</param>
        /// <param name="bomFilePath">Path to BOM file</param>
        /// <param name="environmentHelper">Environment helper for exit handling</param>
        /// <returns>The verified BOM content, or null if verification failed.</returns>
        public string SigningVerificationWithContent(CommonAppSettings appSettings, string bomFilePath, IEnvironmentHelper environmentHelper)
        {
            const int maxAttempts = 2;
            const int retryDelayMilliseconds = 5000;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    var sbomSigningAppSettings = new SBOMSigningVerification.AppSettings
                    {
                        BomFilePath = bomFilePath,
                        Operation = OperationType.Validate,
                        KeyVaultURI = appSettings.SbomSigning.KeyVaultURI,
                        CertificateName = appSettings.SbomSigning.CertificateName,
                        ClientId = appSettings.SbomSigning.ClientId,
                        ClientSecret = appSettings.SbomSigning.ClientSecret,
                        TenantId = appSettings.SbomSigning.TenantId,
                        SBOMSignVerify = appSettings.SbomSigning.SBOMSignVerify
                    };

                    var certificateHelper = new CertificateHelper(sbomSigningAppSettings);
                    var signatureHelper = new SignatureHelper();
                    var jsonFileHelper = new JsonFileHelper(sbomSigningAppSettings, certificateHelper, signatureHelper);

                    (bool isValid, string verifiedContent) = jsonFileHelper.ReadSBOMFile(bomFilePath);

                    if (isValid)
                    {
                        Logger.Info("SBOM Verified successfully.");
                        return verifiedContent;
                    }

                    Logger.Error("SBOM signature verification failed ");
                    environmentHelper.CallEnvironmentExit(-1);
                    return null;
                }
                catch (InvalidOperationException ex)
                {
                    if (attempt < maxAttempts)
                    {
                        Logger.Warn($"SBOM Verification attempt {attempt} failed. Retrying in {retryDelayMilliseconds / 1000} seconds...", ex);
                        System.Threading.Thread.Sleep(retryDelayMilliseconds);
                        continue;
                    }

                    Logger.Error("SBOM Verification failed: Authentication failed. Please rerun the pipeline.", ex);
                    environmentHelper.CallEnvironmentExit(-1);
                    return null;
                }
                catch (Exception ex) when (ex is FileNotFoundException || ex is ArgumentNullException)
                {
                    Logger.Error("SBOM Verification failed: Invalid BOM file or missing argument.", ex);
                    environmentHelper.CallEnvironmentExit(-1);
                    return null;
                }
            }

            return null;
        }
    }
}