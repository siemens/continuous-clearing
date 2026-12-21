// --------------------------------------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
//  SPDX-License-Identifier: MIT
// -------------------------------------------------------------------------------------------------------------------- 

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace SIT.Common.Constants
{
    /// <summary>
    /// Common constants
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class Dataconstant
    {
        #region Fields
        /// <summary>
        /// Dictionary of package type to purl id.
        /// </summary>
        private static Dictionary<string, string> purlids = new Dictionary<string, string>
         {
        {"NPM", "pkg:npm"},
        {"NUGET", "pkg:nuget"},
        {"DEBIAN", "pkg:deb/debian"},
        {"MAVEN", "pkg:maven"},
        {"POETRY", "pkg:pypi"},
        {"CONAN", "pkg:conan"},
        {"ALPINE", "pkg:apk/alpine"},
        {"CARGO", "pkg:cargo"},
         };
        /// <summary>
        /// Identified type: Manually added.
        /// </summary>
        public const string ManullayAdded = "ManuallyAdded";
        /// <summary>
        /// Identified type: Discovered.
        /// </summary>
        public const string Discovered = "Discovered";
        /// <summary>
        /// Identified type: Template added.
        /// </summary>
        public const string TemplateAdded = "TemplateAdded";
        /// <summary>
        /// Identified type: Template updated.
        /// </summary>
        public const string TemplateUpdated = "TemplateUpdated";
        /// <summary>
        /// State: Created.
        /// </summary>
        public const string Created = "Created";
        /// <summary>
        /// State: Newly created.
        /// </summary>
        public const string NewlyCreated = "Newly Created";
        /// <summary>
        /// State: Uploaded.
        /// </summary>
        public const string Uploaded = "Uploaded";
        /// <summary>
        /// State: Available.
        /// </summary>
        public const string Available = "Available";
        /// <summary>
        /// State: Not created.
        /// </summary>
        public const string NotCreated = "Not Created";
        /// <summary>
        /// State: Not uploaded.
        /// </summary>
        public const string NotUploaded = "Not Uploaded";
        /// <summary>
        /// State: New clearing.
        /// </summary>
        public const string NewClearing = "NEW_CLEARING";
        /// <summary>
        /// State: Approved.
        /// </summary>
        public const string Approved = "APPROVED";
        /// <summary>
        /// State: Not available.
        /// </summary>
        public const string NotAvailable = "Not Available";
        /// <summary>
        /// State: Not configured.
        /// </summary>
        public const string NotConfigured = "Not Configured";
        /// <summary>
        /// State: Already uploaded.
        /// </summary>
        public const string AlreadyUploaded = "Already Uploaded";
        /// <summary>
        /// Error: Node module path not found.
        /// </summary>
        public const string NodeModulePathNotFound = "Node Module Path not Found";
        /// <summary>
        /// Error: Component download URL not found.
        /// </summary>
        public const string DownloadUrlNotFound = "Component Download Url not Found!";
        /// <summary>
        /// Error: Source URL not found.
        /// </summary>
        public const string SourceUrlNotFound = "Source URL not found";
        /// <summary>
        /// Error: Package URL not found.
        /// </summary>
        public const string PackageUrlNotFound = "Package URL not found";
        /// <summary>
        /// Error: Package name not found in JFrog.
        /// </summary>
        public const string PackageNameNotFoundInJfrog = "Package name not found in Jfrog";
        /// <summary>
        /// Error: JFrog repo path not found.
        /// </summary>
        public const string JfrogRepoPathNotFound = "Jfrog repo path not found";
        /// <summary>
        /// Error: Not found in JFrog repo.
        /// </summary>
        public const string NotFoundInJFrog = "Not Found in JFrogRepo";
        /// <summary>
        /// Linked By SITCreate.
        /// </summary>
        public const string LinkedByCATool = "Linked By SITCreate";
        /// <summary>
        /// Linked by CA Tool.
        /// </summary>
        public const string LinkedByCAToolOldComment = "Linked by CA Tool";
        /// <summary>
        /// Linked by CA Tool release relation: CONTAINED.
        /// </summary>
        public const string ReleaseRelationContained = "CONTAINED";
        /// <summary>
        /// Release attachment comment.
        /// </summary>
        public const string ReleaseAttachmentComment = "Attached By SIT Create";
        /// <summary>
        /// Forward slash character.
        /// </summary>
        public const char ForwardSlash = '/';
        /// <summary>
        /// Suffix for source URL.
        /// </summary>
        public const string SourceURLSuffix = "/srcfiles?fileinfo=1";
        /// <summary>
        /// CycloneDX Artifactory repo name key.
        /// </summary>
        public const string Cdx_ArtifactoryRepoName = "internal:siemens:clearing:jfrog-repo-name";
        /// <summary>
        /// CycloneDX project type key.
        /// </summary>
        public const string Cdx_ProjectType = "internal:siemens:clearing:project-type";
        /// <summary>
        /// CycloneDX clearing state key.
        /// </summary>
        public const string Cdx_ClearingState = "internal:siemens:clearing:clearing-state";
        /// <summary>
        /// CycloneDX is internal key.
        /// </summary>
        public const string Cdx_IsInternal = "internal:siemens:clearing:is-internal";
        /// <summary>
        /// CycloneDX release URL key.
        /// </summary>
        public const string Cdx_ReleaseUrl = "internal:siemens:clearing:sw360:release-url";
        /// <summary>
        /// CycloneDX Fossology URL key.
        /// </summary>
        public const string Cdx_FossologyUrl = "internal:siemens:clearing:fossology:url";
        /// <summary>
        /// CycloneDX is development key.
        /// </summary>
        public const string Cdx_IsDevelopment = "internal:siemens:clearing:development";
        /// <summary>
        /// CycloneDX optional dev dependency key.
        /// </summary>
        public const string Cdx_OptionalDevDependency = "internal:siemens:clearing:optional-devdependency";
        /// <summary>
        /// CycloneDX identifier type key.
        /// </summary>
        public const string Cdx_IdentifierType = "internal:siemens:clearing:identifier-type";
        /// <summary>
        /// Suffix for Alpine source URL.
        /// </summary>
        public const string AlpineSourceURLSuffix = "?ref_type=heads";
        /// <summary>
        /// CycloneDX JFrog repo path key.
        /// </summary>
        public const string Cdx_JfrogRepoPath = "internal:siemens:clearing:jfrog-repo-path";
        /// <summary>
        /// CycloneDX Siemens filename key.
        /// </summary>
        public const string Cdx_Siemensfilename = "internal:siemens:clearing:siemens:filename";
        /// <summary>
        /// CycloneDX Siemens direct key.
        /// </summary>
        public const string Cdx_SiemensDirect = "internal:siemens:clearing:siemens:direct";
        /// <summary>
        /// CycloneDX exclude component key.
        /// </summary>
        public const string Cdx_ExcludeComponent = "internal:siemens:clearing:sw360:exclude";
        /// <summary>
        /// JFrog Artifactory PyPI normalized name property key.
        /// </summary>
        public const string PypiNormalizedNameKey = "pypi.normalized.name";
        /// <summary>
        /// JFrog Artifactory PyPI version property key.
        /// </summary>
        public const string PypiVersionKey = "pypi.version";
        /// <summary>
        /// Production Fossology URL.
        /// </summary>
        public const string ProductionFossologyURL = "automation.fossology";
        /// <summary>
        /// Stage Fossology URL.
        /// </summary>
        public const string StageFossologyURL = "stage.fossology";
        /// <summary>
        /// Scan available state.
        /// </summary>
        public const string ScanAvailableState = "SCAN_AVAILABLE";
        /// <summary>
        /// Sent to clearing state.
        /// </summary>
        public const string SentToClearingState = "SENT_TO_CLEARING_TOOL";
        /// <summary>
        /// Type jar suffix.
        /// </summary>
        public const string TypeJarSuffix = "?type=jar";
        /// <summary>
        /// GitHub URL for continuous-clearing.
        /// </summary>
        public const string GithubUrl = "https://github.com/siemens/continuous-clearing";
        /// <summary>
        /// Standard SBOM URL.
        /// </summary>
        public const string StandardSbomUrl = "https://sbom.siemens.io/";
        /// <summary>
        /// SBOM spec version string.
        /// </summary>
        public const string SbomSpecVersionString = "1.6";
        /// <summary>
        /// Moderation request message.
        /// </summary>
        public const string ModerationRequestMessage = "Moderation request is created";
        /// <summary>
        /// CycloneDX SPDX file name key.
        /// </summary>
        public const string Cdx_SpdxFileName = "internal:siemens:clearing:spdx-file-name";
        /// <summary>
        /// SPDX import string.
        /// </summary>
        public const string SpdxImport = "SPDXImport";
        /// <summary>
        /// Scan string.
        /// </summary>
        public const string Scan = "Scan";
        /// <summary>
        /// Create string.
        /// </summary>
        public const string Create = "Create";
        /// <summary>
        /// Upload string.
        /// </summary>
        public const string Upload = "Upload";
        /// <summary>
        /// Purl ID suffix.
        /// </summary>
        public const string PurlIDSuffix = "?arch=source";

        /// <summary>
        /// Purl qualifier key for architecture.
        /// </summary>
        public const string PurlArchQualifierKey = "arch";
        /// <summary>
        /// Purl qualifier value indicating a source package.
        /// </summary>
        public const string PurlSourceQualifierValue = "source";

        /// <summary>
        /// Project type key for NPM.
        /// </summary>
        public const string NpmProjectType = "NPM";
        /// <summary>
        /// Project type key for NuGet.
        /// </summary>
        public const string NugetProjectType = "NUGET";
        /// <summary>
        /// Project type key for Debian.
        /// </summary>
        public const string DebianProjectType = "DEBIAN";
        /// <summary>
        /// Project type key for Maven.
        /// </summary>
        public const string MavenProjectType = "MAVEN";
        /// <summary>
        /// Project type key for Poetry (PyPI).
        /// </summary>
        public const string PoetryProjectType = "POETRY";
        /// <summary>
        /// Project type key for Conan.
        /// </summary>
        public const string ConanProjectType = "CONAN";
        /// <summary>
        /// Project type key for Alpine.
        /// </summary>
        public const string AlpineProjectType = "ALPINE";
        /// <summary>
        /// Project type key for Cargo.
        /// </summary>
        public const string CargoProjectType = "CARGO";

        // TOML key names used in poetry.lock / uv.lock files.
        /// <summary>TOML key for a package entry.</summary>
        public const string TomlKeyPackage = "package";
        /// <summary>TOML key for a package name.</summary>
        public const string TomlKeyName = "name";
        /// <summary>TOML key for a package version.</summary>
        public const string TomlKeyVersion = "version";
        /// <summary>TOML key for a package source table.</summary>
        public const string TomlKeySource = "source";
        /// <summary>TOML key for the package metadata table.</summary>
        public const string TomlKeyMetadata = "metadata";
        /// <summary>TOML key for a package dependencies array.</summary>
        public const string TomlKeyDependencies = "dependencies";
        /// <summary>TOML key for the uv dev-dependencies table.</summary>
        public const string TomlKeyDevDependencies = "dev-dependencies";
        /// <summary>TOML key for the legacy requires-dev table.</summary>
        public const string TomlKeyRequiresDev = "requires-dev";
        /// <summary>TOML key for a uv dev-group include-group reference.</summary>
        public const string TomlKeyIncludeGroup = "include-group";
        /// <summary>TOML source key identifying a virtual root project.</summary>
        public const string TomlKeySourceVirtual = "virtual";
        /// <summary>TOML source key identifying an editable root project.</summary>
        public const string TomlKeySourceEditable = "editable";
        /// <summary>TOML key for poetry package groups.</summary>
        public const string TomlKeyGroups = "groups";
        /// <summary>TOML key for a poetry package category.</summary>
        public const string TomlKeyCategory = "category";
        /// <summary>Placeholder value returned by the Tommy TOML library when a key is absent.</summary>
        public const string TommyLazyPlaceholder = "Tommy.TomlLazy";

        /// <summary>
        /// Parent component name: .NET Runtime.
        /// </summary>
        public const string NameNetRuntime = ".Net Runtime";

        /// <summary>
        /// Parent component name: .NET WindowsDesktop Runtime.
        /// </summary>
        public const string NameNetDesktopRuntime = ".NET WindowsDesktop";

        /// <summary>
        /// Parent component name: ASP.NET Core.
        /// </summary>
        public const string NameAspnetCore = "ASP.NET Core";

        /// <summary>
        /// Hardcoded sourcecode URL templates for well-known .NET framework parent components that are
        /// not resolvable via the standard NuGet nuspec lookup.
        /// Each template contains a "{0}" placeholder to be substituted with the component version.
        /// </summary>
       
        #endregion

        #region Properties
        // No properties present.
        #endregion

        #region Constructors
        // No constructors present.
        #endregion

        #region Methods
        /// <summary>
        /// Gets the dictionary of package type to purl id.
        /// </summary>
        /// <returns>The dictionary mapping package type to purl id.</returns>
        public static Dictionary<string, string> PurlCheck()
        {
            return purlids;
        }
        #endregion

        #region Events
        // No events present.
        #endregion
    }
}