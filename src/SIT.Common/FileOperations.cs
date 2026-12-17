// --------------------------------------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
//  SPDX-License-Identifier: MIT
// -------------------------------------------------------------------------------------------------------------------- 

using CycloneDX.Models;
using log4net;
using Newtonsoft.Json;
using SIT.Common.Constants;
using SIT.Common.Interface;
using SIT.SBOMSigningVerification.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security;

namespace SIT.Common
{
    /// <summary>
    /// FileOperations class - responsible for writing , reading the file
    /// </summary>
    public class FileOperations : IFileOperations
    {
        #region Fields

        static readonly ILog Logger = LoggerFactory.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly EnvironmentHelper environmentHelper = new EnvironmentHelper();
        static readonly SbomSigningValidation sbomSigningValidation = new();
        private static readonly SignatureHelper signatureHelper = new();
        private const string ResultFailure = "failure";
        private const string ResultSuccess = "success";
        #endregion

        #region Properties

        public static string CatoolBomFilePath { get; set; }
        private const string FileOperationsMessage = "File Operations";
        private const string LogMessage = "Generated FilePath: {0}";

        #endregion

        #region Methods

        /// <summary>
        /// Validates that the file path exists and is not null or whitespace.
        /// </summary>
        /// <param name="filePath">The file path to validate.</param>
        public void ValidateFilePath(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                LogHandlingHelper.ExceptionErrorHandling($"Given file path is empty or null", "Method:ValidateFilePath()", new ArgumentException($"Invalid value for the {nameof(filePath)} - {filePath}"), "Provide valid file path");
                throw new ArgumentException($"Invalid value for the {nameof(filePath)} - {filePath}");
            }

            if (!File.Exists(filePath))
            {
                LogHandlingHelper.ExceptionErrorHandling($"File not exist in given path", "Method:ValidateFilePath()", new FileNotFoundException($"Invalid value for the {nameof(filePath)} - {filePath}"), "Provide valid file path");
                throw new FileNotFoundException($"The {nameof(filePath)}  is not found at this path- {filePath}");
            }
        }

        /// <summary>
        /// writes the content to the specified file
        /// </summary>
        /// <typeparam name="T">The type of data to write.</typeparam>
        /// <param name="dataToWrite">The data to write to the file.</param>
        /// <param name="folderPath">The folder path where the file will be written.</param>
        /// <param name="fileNameWithExtension">The file name with extension.</param>
        /// <param name="projectName">The project name to prefix the file name.</param>
        /// <returns>"success" if the operation succeeded; otherwise, "failure".</returns>
        public string WriteContentToFile<T>(T dataToWrite, string folderPath, string fileNameWithExtension, string projectName)
        {
            return ExecuteFileOperation(FileOperationsMessage, nameof(WriteContentToFile), $"FolderPath: {folderPath}, FileName: {fileNameWithExtension}", () =>
            {
                Logger.DebugFormat("WriteContentToFile(): Starting to write content to file. FolderPath: {0}, FileName: {1}, ProjectName: {2}", folderPath, fileNameWithExtension, projectName);

                string jsonString = JsonConvert.SerializeObject(dataToWrite, Formatting.Indented);

                string fileName = $"{projectName}_{fileNameWithExtension}";

                string filePath = Path.Combine(folderPath, fileName);
                Logger.DebugFormat(LogMessage, filePath);

                BackupTheGivenFile(folderPath, fileName);
                File.WriteAllText(filePath, jsonString);
                Logger.Debug("WriteContentToFile():Content successfully written to file.");
            });
        }

        /// <summary>
        /// Writes the content to the output BOM file.
        /// </summary>
        /// <typeparam name="T">The type of data to write.</typeparam>
        /// <param name="dataToWrite">The data to write to the BOM file.</param>
        /// <param name="folderPath">The folder path where the file will be written.</param>
        /// <param name="fileNameWithExtension">The file name with extension.</param>
        /// <param name="projectName">The project name to prefix the file name.</param>
        /// <returns>"success" if the operation succeeded; otherwise, "failure".</returns>
        public string WriteContentToOutputBomFile<T>(T dataToWrite, string folderPath, string fileNameWithExtension, string projectName, CommonAppSettings appSettings)
        {
            return ExecuteFileOperation(FileOperationsMessage, nameof(WriteContentToOutputBomFile), $"FolderPath: {folderPath}, FileName: {fileNameWithExtension}", () =>
            {
                Logger.DebugFormat("WriteContentToOutputBomFile(): Starting to write BOM content to file. FolderPath: {0}, FileName: {1}, ProjectName: {2}", folderPath, fileNameWithExtension, projectName);
                string fileName = $"{projectName}_{fileNameWithExtension}";

                string filePath = CatoolBomFilePath = Path.Combine(folderPath, fileName);
                Logger.DebugFormat(LogMessage, filePath);

                BackupTheGivenFile(folderPath, fileName);
                string bomContent = dataToWrite.ToString();
                bomContent = signatureHelper.RemoveSignature(bomContent);
                bomContent = SignBomContentWithRetry(appSettings, filePath, bomContent);

                File.WriteAllText(filePath, bomContent);

                Logger.Debug("WriteContentToOutputBomFile():Content successfully written to file.");
            });
        }

        /// <summary>
        /// Signs the given BOM content, retrying once on a transient authentication/Key Vault failure.
        /// </summary>
        /// <param name="appSettings">Application settings containing signing configuration.</param>
        /// <param name="filePath">Path to the BOM file being signed.</param>
        /// <param name="bomContent">The BOM content to sign.</param>
        /// <returns>The signed BOM content, or the original content if signing is not required.</returns>
        private static string SignBomContentWithRetry(CommonAppSettings appSettings, string filePath, string bomContent)
        {
            if (!appSettings.SbomSigning.SBOMSignVerify)
            {
                Logger.Warn("SBOM signing is mandatory. SBOMSignVerify must be set to true.");
                return bomContent;
            }

            const int maxAttempts = 2;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                bool isLastAttempt = attempt == maxAttempts;

                if (TrySignBomContent(appSettings, filePath, bomContent, isLastAttempt, out string signedContent))
                {
                    return signedContent;
                }

                if (signedContent == null)
                {
                    // Non-retryable failure (config error or final attempt) already logged and exited.
                    return bomContent;
                }
            }

            return bomContent;
        }

        /// <summary>
        /// Attempts a single SBOM signing operation.
        /// </summary>
        /// <param name="appSettings">Application settings containing signing configuration.</param>
        /// <param name="filePath">Path to the BOM file being signed.</param>
        /// <param name="bomContent">The BOM content to sign.</param>
        /// <param name="isLastAttempt">Whether this is the final retry attempt.</param>
        /// <param name="signedContent">The signed content on success; null if the caller should stop retrying.</param>
        /// <returns>True if signing succeeded; false otherwise (caller should either retry or stop based on <paramref name="signedContent"/>).</returns>
        private static bool TrySignBomContent(CommonAppSettings appSettings, string filePath, string bomContent, bool isLastAttempt, out string signedContent)
        {
            try
            {
                signedContent = sbomSigningValidation.PerformSbomSigning(appSettings, "sign", filePath, bomContent);
                return true;
            }
            catch (InvalidOperationException ex)
            {
                signedContent = HandleSigningAuthenticationFailure(ex, isLastAttempt, bomContent);
                return false;
            }
            catch (ArgumentException ex)
            {
                Logger.Error("SBOM signing failed: Invalid SBOM signing configuration. Please verify the required settings.", ex);
                environmentHelper.CallEnvironmentExit(-1);
                signedContent = null;
                return false;
            }
        }

        /// <summary>
        /// Handles a transient SBOM signing authentication failure: waits and signals retry when
        /// attempts remain, or logs a final failure message and triggers exit on the last attempt.
        /// </summary>
        /// <param name="ex">The exception raised by the signing operation.</param>
        /// <param name="isLastAttempt">Whether this is the final retry attempt.</param>
        /// <param name="bomContent">The original BOM content, returned unchanged when retrying.</param>
        /// <returns>The original BOM content if retrying; null if the caller should stop.</returns>
        private static string HandleSigningAuthenticationFailure(InvalidOperationException ex, bool isLastAttempt, string bomContent)
        {
            const int retryDelayMilliseconds = 5000;

            if (!isLastAttempt)
            {
                Logger.Debug($"SBOM signing attempt failed. Retrying in {retryDelayMilliseconds / 1000} seconds...", ex);
                System.Threading.Thread.Sleep(retryDelayMilliseconds);
                return bomContent;
            }

            Logger.Error("SBOM signing failed: Authentication failed. Please rerun the pipeline.", ex);
            environmentHelper.CallEnvironmentExit(-1);
            return null;
        }

        /// <summary>
        /// Combines components from an existing BOM file with new components.
        /// </summary>
        /// <param name="components">The new BOM components to combine.</param>
        /// <param name="filePath">The file path of the existing BOM file.</param>
        /// <returns>A BOM containing the combined components and dependencies.</returns>
        public Bom CombineComponentsFromExistingBOM(Bom components, string filePath)
        {
            Bom comparisonData = new Bom();

            try
            {

                if (File.Exists(filePath))
                {

                    StreamReader fileRead = new StreamReader(filePath);
                    var content = fileRead.ReadToEnd();
                    try
                    {
                        comparisonData = JsonConvert.DeserializeObject<Bom>(content);
                    }
                    catch (JsonSerializationException)
                    {
                        comparisonData = CycloneDX.Json.Serializer.Deserialize(content);
                    }

                    fileRead.Close();
                    List<Component> list = new(comparisonData.Components.Count + components.Components.Count);
                    list.AddRange(comparisonData.Components);
                    list.AddRange(components.Components);
                    comparisonData.Components = list;

                    comparisonData.Components = comparisonData.Components?.GroupBy(x => new { x.Name, x.Version }).Select(y => y.First()).ToList();

                    if (comparisonData.Dependencies != null && comparisonData.Dependencies.Count > 0)
                    {
                        comparisonData.Dependencies.AddRange(components.Dependencies);
                    }
                    else
                    {
                        comparisonData.Dependencies = components.Dependencies;
                    }
                    comparisonData.Dependencies = comparisonData.Dependencies?.GroupBy(x => new { x.Ref }).Select(y => y.First()).ToList();
                    //Update Compositions section
                    UpdateCompositions(ref components, ref comparisonData);
                }
                else
                {
                    LogHandlingHelper.BasicErrorHandling($"Combine components in already existing Bomfile", "CombineComponentsFromExistingBOM()", $"Invalid path entered. Please check in {filePath} if the comparison BOM path entered is correct.", "Ensure the file path is correct and the file exists.");
                    Logger.Error($"Error:Invalid path entered,Please check if the comparison BOM  path entered is correct");
                    throw new FileNotFoundException();
                }
            }
            catch (IOException e)
            {
                LogHandlingHelper.ExceptionErrorHandling("Combine components in already existing Bomfile", "CombineComponentsFromExistingBOM()", e);
                Environment.ExitCode = -1;
                Logger.Error($"Error:Invalid path entered,Please check if the comparison BOM  path entered is correct", e);
            }
            catch (UnauthorizedAccessException e)
            {
                LogHandlingHelper.ExceptionErrorHandling("Combine components in already existing Bomfile", "CombineComponentsFromExistingBOM()", e);
                Environment.ExitCode = -1;
                Logger.Error($"Error:Invalid path entered,Please check if the comparison BOM path entered is correct", e);
            }
            return comparisonData;
        }

        /// <summary>
        /// Writes the content to a CycloneDX file.
        /// </summary>
        /// <typeparam name="T">The type of data to write.</typeparam>
        /// <param name="dataToWrite">The data to write to the file.</param>
        /// <param name="filePath">The folder path where the file will be written.</param>
        /// <param name="fileNameWithExtension">The file name with extension to copy and write.</param>
        /// <returns>"success" if the operation succeeded; otherwise, "failure".</returns>
        public string WriteContentToCycloneDXFile<T>(T dataToWrite, string filePath, string fileNameWithExtension)
        {
            return ExecuteFileOperation("Write content to CycloneDX File", nameof(WriteContentToCycloneDXFile), $"FolderPath: {filePath}, FileName: {fileNameWithExtension}", () =>
            {
                Logger.DebugFormat("WriteContentToCycloneDXFile(): Starting to write content to CycloneDX file. FolderPath: {0}, FileName: {1}", filePath, fileNameWithExtension);
                string jsonString = JsonConvert.SerializeObject(dataToWrite, Formatting.Indented);
                string filename = Path.GetFileName(fileNameWithExtension);
                filePath = $"{filePath}\\{filename}";
                File.Copy(fileNameWithExtension, filePath);
                File.WriteAllText(filePath, jsonString);
                Logger.Debug("WriteContentToCycloneDXFile():Content successfully written to CycloneDX file.");
            });
        }

        /// <summary>
        /// Backs up the given file by moving it with a timestamp prefix.
        /// </summary>
        /// <param name="folderPath">The folder path containing the file to backup.</param>
        /// <param name="fileName">The file name to backup.</param>
        private static void BackupTheGivenFile(string folderPath, string fileName)
        {
            string oldFile = Path.Combine(folderPath, fileName);
            string newFile = string.Format("{0}/{1:MM-dd-yyyy_HHmm_ss}_{2}_{3}", folderPath, DateTime.Now, FileConstant.backUpKey, fileName);
            Logger.DebugFormat("BackupTheGivenFile(): Starting backup process. OldFile: {0}, NewFile: {1}", oldFile, newFile);
            try
            {
                if (File.Exists(oldFile))
                {
                    File.Move(oldFile, newFile);
                    Logger.DebugFormat("BackupTheGivenFile(): Successfully created backup of {0} at {1}", oldFile, newFile);
                }
            }
            catch (IOException ex)
            {
                LogHandlingHelper.ExceptionErrorHandling("Backup BOM File", "BackupTheGivenFile()", ex, $"OldFile: {oldFile}, NewFile: {newFile}");
                Logger.Error($"Error occurred while generating backup BOM file", ex);
                Environment.ExitCode = -1;
            }
            catch (NotSupportedException ex)
            {
                LogHandlingHelper.ExceptionErrorHandling("Backup BOM File", "BackupTheGivenFile()", ex, $"OldFile: {oldFile}, NewFile: {newFile}");
                Logger.Error($"Error occurred while generating backup BOM file", ex);
                Environment.ExitCode = -1;
            }
            catch (UnauthorizedAccessException ex)
            {
                LogHandlingHelper.ExceptionErrorHandling("Backup BOM File", "BackupTheGivenFile()", ex, $"OldFile: {oldFile}, NewFile: {newFile}");
                Logger.Error($"Error occurred while generating backup BOM file", ex);
                Environment.ExitCode = -1;
            }
        }

        /// <summary>
        /// Writes the content to a file for tracking multiple versions.
        /// </summary>
        /// <typeparam name="T">The type of data to write.</typeparam>
        /// <typeparam name="T">The type of data to write.</typeparam>
        /// <param name="dataToWrite">The data to write to the file.</param>
        /// <param name="folderPath">The folder path where the file will be written.</param>
        /// <param name="fileNameWithExtension">The file name with extension.</param>
        /// <param name="projectName">The project name to prefix the file name.</param>
        /// <returns>"success" if the operation succeeded; otherwise, "failure".</returns>
        public string WriteContentToMultipleVersionsFile<T>(T dataToWrite, string folderPath, string fileNameWithExtension, string projectName)
        {
            return ExecuteFileOperation("Write content to Multiple Versions File", nameof(WriteContentToMultipleVersionsFile), $"FolderPath: {folderPath}, FileName: {fileNameWithExtension}", () =>
            {
                Logger.DebugFormat("WriteContentToMultipleVersionsFile(): Starting to write content to Multiple Versions file. FolderPath: {0}, FileName: {1}, ProjectName: {2}", folderPath, fileNameWithExtension, projectName);
                string jsonString = JsonConvert.SerializeObject(dataToWrite, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                string fileName = $"{projectName}_{fileNameWithExtension}";

                string filePath = Path.Combine(folderPath, fileName);
                Logger.DebugFormat(LogMessage, filePath);
                BackupTheGivenFile(folderPath, fileName);
                File.WriteAllText(filePath, jsonString);
                Logger.Debug("WriteContentToMultipleVersionsFile():Content successfully written to the file.");
            });
        }

        /// <summary>
        /// Executes a file operation with centralized exception handling for IO, access, and security errors.
        /// </summary>
        /// <param name="operationDescription">A description of the operation for error logging.</param>
        /// <param name="methodName">The name of the calling method.</param>
        /// <param name="errorContext">Additional context information for error logging.</param>
        /// <param name="fileAction">The file operation action to execute.</param>
        /// <returns>"success" if the operation succeeded; otherwise, "failure".</returns>
        private static string ExecuteFileOperation(string operationDescription, string methodName, string errorContext, Action fileAction)
        {
            try
            {
                fileAction();
            }
            catch (IOException e)
            {
                LogHandlingHelper.ExceptionErrorHandling(operationDescription, $"{methodName}()", e, errorContext);
                return ResultFailure;
            }
            catch (UnauthorizedAccessException e)
            {
                LogHandlingHelper.ExceptionErrorHandling(operationDescription, $"{methodName}()", e, errorContext);
                return ResultFailure;
            }
            catch (SecurityException e)
            {
                LogHandlingHelper.ExceptionErrorHandling(operationDescription, $"{methodName}()", e, errorContext);
                return ResultFailure;
            }
            Logger.DebugFormat("{0}():Completed writing content to the file.", methodName);
            return ResultSuccess;
        }

        /// <summary>
        /// Updates the compositions section by merging source and target BOM compositions.
        /// </summary>
        /// <param name="components">The source BOM with compositions to merge.</param>
        /// <param name="comparisonData">The target BOM to update with compositions.</param>
        private static void UpdateCompositions(ref Bom components, ref Bom comparisonData)
        {
            // Early return if there are no compositions to process
            if (components.Compositions == null || components.Compositions.Count == 0)
            {
                return;
            }

            // If target has no compositions, simply assign the source compositions
            if (comparisonData.Compositions == null || comparisonData.Compositions.Count == 0)
            {
                comparisonData.Compositions = components.Compositions;
                return;
            }

            // Process each source composition
            foreach (var sourceComposition in components.Compositions)
            {
                var matchingComposition = FindMatchingComposition(comparisonData.Compositions, sourceComposition);

                if (matchingComposition != null)
                {
                    MergeDependencies(sourceComposition, matchingComposition);
                }
                else
                {
                    comparisonData.Compositions.Add(sourceComposition);
                }
            }
        }

        /// <summary>
        /// Finds a matching composition in the compositions list based on assembly equality.
        /// </summary>
        /// <param name="compositions">The list of compositions to search.</param>
        /// <param name="sourceComposition">The source composition to match.</param>
        /// <returns>The matching composition if found; otherwise, null.</returns>
        private static Composition FindMatchingComposition(List<Composition> compositions, Composition sourceComposition)
        {
            return compositions.FirstOrDefault(c =>
                c.Assemblies != null &&
                sourceComposition.Assemblies != null &&
                c.Assemblies.SequenceEqual(sourceComposition.Assemblies));
        }

        /// <summary>
        /// Merges dependencies from source composition to target composition.
        /// </summary>
        /// <param name="source">The source composition with dependencies to merge.</param>
        /// <param name="target">The target composition to receive dependencies.</param>
        private static void MergeDependencies(Composition source, Composition target)
        {
            if (source.Dependencies == null || source.Dependencies.Count == 0)
            {
                return;
            }

            // Initialize dependencies collection if null
            target.Dependencies ??= new List<string>();

            // Add only unique dependencies using LINQ
            var newDependencies = source.Dependencies.Where(d => !target.Dependencies.Contains(d));
            target.Dependencies.AddRange(newDependencies);
        }

        #endregion
    }
}
