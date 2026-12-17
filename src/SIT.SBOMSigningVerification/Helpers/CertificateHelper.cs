// --------------------------------------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
//  SPDX-License-Identifier: MIT
// -------------------------------------------------------------------------------------------------------------------- 


using Azure;
using Azure.Identity;
using Azure.Security.KeyVault.Keys.Cryptography;
using log4net;
using Polly;
using Polly.Retry;
using SIT.SBOMSigningVerification.Interface;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace SIT.SBOMSigningVerification.Helpers
{
    public class CertificateHelper : ICertificateHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType ?? typeof(CertificateHelper));
        readonly AppSettings appSettings;
        readonly Action<int> exitAction;

        /// <param name="commonAppSettings">Application settings containing signing configuration.</param>
        /// <param name="exitAction">
        /// Action invoked on fatal error to exit the application (e.g., <see cref="Environment.Exit(int)"/>).
        /// Defaults to a no-op when not provided, in which case the failure is instead surfaced by
        /// throwing an <see cref="InvalidOperationException"/>. Callers that want the process to
        /// terminate on fatal signing/verification failures (e.g. production pipelines) should pass
        /// an explicit exit action such as <c>environmentHelper.CallEnvironmentExit</c>.
        /// </param>
        public CertificateHelper(AppSettings commonAppSettings, Action<int>? exitAction = null)
        {
            appSettings = commonAppSettings;
            this.exitAction = exitAction ?? (_ => { });
        }
        /// <summary>
        /// Signs the sbom content
        /// </summary>
        /// <param name="bomcontent">args</param>
        /// <returns>signature</returns>
        public byte[] SignCertificate(string content)
        {
            ValidateAzureKeyVaultSettings();

            return ExecuteWithRetry(() =>
            {
                var clientSecretCredential = new ClientSecretCredential(
                    appSettings.TenantId,
                    appSettings.ClientId,
                    appSettings.ClientSecret);

                var cryptoClient = new CryptographyClient(
                    new Uri($"{appSettings.KeyVaultURI}/keys/{appSettings.CertificateName}"),
                    clientSecretCredential);

                byte[] dataToSign = Encoding.UTF8.GetBytes(content);
                byte[] hash = SHA256.HashData(dataToSign);
                var signResult = cryptoClient.Sign(SignatureAlgorithm.RS256, hash);

                if (signResult?.Signature == null || signResult.Signature.Length == 0)
                {
                    const string errorMsg = "Azure Key Vault returned null or empty signature.";
                    Logger.Error(errorMsg);
                    throw new InvalidOperationException(errorMsg);
                }

                return signResult.Signature;
            });
        }

        /// <summary>
        /// Verifying signature
        /// </summary>
        /// <param name="content"></param>
        /// <param name="signature"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public bool VerifySignature(string content, string signature)
        {
            ValidateAzureKeyVaultSettings();

            return ExecuteWithRetry(() =>
            {
                var clientSecretCredential = new ClientSecretCredential(
                    appSettings.TenantId,
                    appSettings.ClientId,
                    appSettings.ClientSecret);

                var cryptoClient = new CryptographyClient(
                    new Uri($"{appSettings.KeyVaultURI}/keys/{appSettings.CertificateName}"),
                    clientSecretCredential);

                byte[] dataToVerify = Encoding.UTF8.GetBytes(content);
                byte[] hash = SHA256.HashData(dataToVerify);
                byte[] sign = Convert.FromBase64String(signature);

                VerifyResult verifyResult = cryptoClient.Verify(SignatureAlgorithm.RS256, hash, sign);

                return verifyResult.IsValid;
            });
        }

        /// <summary>
        /// The retry wait intervals (in seconds) applied between attempts, mirroring the shared
        /// <c>ApiConstant.APIRetryIntervals</c> used for SW360 API retries ([5, 10, 30] seconds), so Key
        /// Vault retry behavior stays consistent with the rest of the application.
        /// </summary>
        private static readonly IReadOnlyList<int> RetryIntervalsSeconds = [5, 10, 30];

        /// <summary>
        /// Executes the given Key Vault operation using a Polly retry policy that retries on transient
        /// failures (e.g. network issues, timeouts, 5xx/408 responses) using the same retry intervals as
        /// SW360 API calls, while excluding non-transient 401/403 failures (e.g. invalid credentials or
        /// firewall-blocked requests) that cannot be resolved by retrying. A single warning is logged to
        /// the CLI once a retry is triggered, rather than once per attempt.
        /// </summary>
        /// <typeparam name="T">The return type of the operation.</typeparam>
        /// <param name="operation">The Key Vault operation to execute.</param>
        /// <returns>The result of the operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the operation fails on all attempts and the exit action does not terminate the process (e.g. in tests).</exception>
        private T ExecuteWithRetry<T>(Func<T> operation)
        {
            bool warningLogged = false;

            RetryPolicy retryPolicy = Policy
                .Handle<RequestFailedException>(IsTransientFailure)
                .Or<HttpRequestException>()
                .WaitAndRetry(RetryIntervalsSeconds.Count,
                    attempt => TimeSpan.FromSeconds(RetryIntervalsSeconds[attempt - 1]),
                    onRetry: (ex, _, attempt, _) =>
                    {
                        string contextMsg = $"Error occurred while validating the content for certificate '{appSettings.CertificateName}' in Key Vault '{appSettings.KeyVaultURI}': {ex.Message}";
                        Logger.DebugFormat("Retry attempt {0} for Key Vault operation on certificate '{1}': {2}", attempt, appSettings.CertificateName, ex.Message);

                        if (!warningLogged)
                        {
                            Logger.Warn($"Retry attempt initiated: {contextMsg}", ex);
                            warningLogged = true;
                        }
                    });

            try
            {
                return retryPolicy.Execute(operation);
            }
            catch (Exception ex)
            {
                string contextMsg = $"Error occurred while validating the content for certificate '{appSettings.CertificateName}' in Key Vault '{appSettings.KeyVaultURI}': {ex.Message}";
                Logger.Error($"SBOM signing failed: {contextMsg} Please rerun the pipeline.", ex);
                exitAction(-1);

                // exitAction is expected to terminate the process; if it doesn't (e.g. a mocked
                // action in tests), surface the failure instead of silently returning default(T).
                throw new InvalidOperationException(contextMsg, ex);
            }
        }

        /// <summary>
        /// Determines whether a Key Vault failure is transient and worth retrying. Excludes 401/403
        /// responses (e.g. invalid credentials or firewall-blocked requests), which will not succeed
        /// on retry.
        /// </summary>
        /// <param name="ex">The exception raised by the Key Vault operation.</param>
        /// <returns>True if the failure is transient and should be retried; otherwise false.</returns>
        private static bool IsTransientFailure(RequestFailedException ex)
        {
            return ex.Status != (int)HttpStatusCode.Unauthorized && ex.Status != (int)HttpStatusCode.Forbidden;
        }


        /// <summary>
        /// Validates that all required Azure Key Vault settings are present and not empty.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when one or more required settings are missing or empty.</exception>
        private void ValidateAzureKeyVaultSettings()
        {
            var settings = new Dictionary<string, string>
            {
                { DataConstant.TenantId, appSettings.TenantId ?? string.Empty },
                { DataConstant.ClientId, appSettings.ClientId ?? string.Empty },
                { DataConstant.ClientSecret, appSettings.ClientSecret ?? string.Empty },
                { DataConstant.CertificateName, appSettings.CertificateName ?? string.Empty },
                { DataConstant.KeyVaultURI, appSettings.KeyVaultURI ?? string.Empty }
            };

            var missingSettings = settings
                .Where(s => string.IsNullOrEmpty(s.Value))
                .Select(s => s.Key)
                .ToList();

            if (missingSettings.Count != 0)
            {
                string missingSettingsList = string.Join(", ", missingSettings);
                string errorMsg = $"The following required settings are missing or empty: {missingSettingsList}. Please ensure you have provided all the required arguments.";
                throw new ArgumentException(errorMsg);
            }
        }
    }

}
