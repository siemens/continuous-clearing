// --------------------------------------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
// --------------------------------------------------------------------------------------------------------------------

using log4net;
using SIT.Common.Constants;
using SIT.Common.Interface;
using SIT.Common.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;

namespace SIT.Common
{
    /// <summary>
    /// Common Application settings
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class CommonAppSettings
    {
        public static string PackageUrlApi { get; set; } = $"https://www.nuget.org/api/v2/package/";
        public static string SourceURLNugetApi { get; set; } = $"https://api.nuget.org/v3-flatcontainer/";
        public static string SourceURLMavenApi { get; set; } = $"https://repo.maven.apache.org/maven2/";
        public static string SnapshotBaseURL { get; set; } = $"https://snapshot.debian.org/mr/";
        public static string SnapshotDownloadURL { get; set; } = $"https://snapshot.debian.org/archive/";
        public static string PyPiURL { get; set; } = $"https://pypi.org/pypi/";
        public static string SourceURLConan { get; set; } = "https://raw.githubusercontent.com/conan-io/conan-center-index/master/recipes/";
        public static string AlpineAportsGitURL { get; set; } = $"https://github.com/alpinelinux/aports.git";

        public static string SourceUrlForCargo { get; set; } = $"api/v1/crates/";
        public static string SourceBaseUrlForCargo { get; set; } = $"https://crates.io";
        public static string NetRuntimeSourceUrlTemplate { get; set; } = "https://github.com/dotnet/runtime/archive/refs/tags/v{0}.zip";
        public static string AspnetCoreSourceUrlTemplate { get; set; } = "https://github.com/dotnet/aspnetcore/archive/refs/tags/v{0}.zip";
        public static string NetDesktopRuntimeSourceUrlTemplate { get; set; } = "https://github.com/dotnet/windowsdesktop/archive/refs/tags/v{0}.zip";
        public bool Verbose { get; set; } = false;
        private string m_ProjectType;
        public CommonAppSettings()
        {
            Directory = new Directory();
        }

        public int TimeOut { get; set; } = 800;
        public string ProjectType
        {
            get
            {
                return m_ProjectType;
            }
            set
            {
                CommonHelper.CheckNullOrEmpty(nameof(ProjectType), value);
                m_ProjectType = value;
            }
        }
        public bool MultipleProjectType { get; set; } = false;
        public string ToolVersion { get; set; } = string.Empty;
        public Telemetry Telemetry { get; set; }
        public SW360 SW360 { get; set; }
        public Directory Directory { get; set; }
        public Jfrog Jfrog { get; set; }
        public Config Npm { get; set; }
        public Config Nuget { get; set; }
        public Config Maven { get; set; }
        public Config Debian { get; set; }
        public Config Alpine { get; set; }
        public Config Poetry { get; set; }
        public Config Conan { get; set; }
        public Config Cargo { get; set; }
        public Config Choco { get; set; }
        public string Mode { get; set; } = string.Empty;
        public SbomSigningConfig SbomSigning { get; set; }

        public bool IsTestMode
        {
            get
            {
                return string.Compare(Mode, "test", true) == 0;
            }

        }
    }
    [ExcludeFromCodeCoverage]
    public class Telemetry
    {
        public bool Enable { get; set; } = true;
        public string ApplicationInsightsConnectionString { get; set; }
    }
    [ExcludeFromCodeCoverage]
    public class SW360
    {
        private string m_URL;
        public string ProjectName { get; set; }
        public string ProjectID { get; set; }
        public string AuthTokenType { get; set; } = "Bearer";
        public string Token { get; set; }
        public Keycloak Keycloak { get; set; }
        public Fossology Fossology { get; set; }
        public bool IgnoreDevDependency { get; set; } = true;
        public List<string> ExcludeComponents { get; set; }
        public string URL
        {
            get
            {
                return m_URL;
            }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    m_URL = value.TrimEnd(Dataconstant.ForwardSlash);
                }
            }
        }

    }
    [ExcludeFromCodeCoverage]
    public class Keycloak
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
    }
    [ExcludeFromCodeCoverage]
    public class Fossology
    {
        private string m_FOSSURL;
        public string URL
        {
            get
            {
                return m_FOSSURL;
            }
            set
            {
                if (!AppDomain.CurrentDomain.FriendlyName.Contains("SIT.Scan") &&
                    !AppDomain.CurrentDomain.FriendlyName.Contains("SIT.Upload") &&
                    !string.IsNullOrEmpty(value))
                {
                    m_FOSSURL = value.TrimEnd(Dataconstant.ForwardSlash);
                }
            }
        }
        public bool EnableTrigger { get; set; }
    }
    public class Jfrog
    {
        private string m_Token;

        public string URL { get; set; }

        public string Token
        {
            get
            {
                return m_Token;
            }
            set
            {
                CommonHelper.CheckNullOrEmpty(nameof(Token), value);
                m_Token = value;
            }
        }

        public bool DryRun { get; set; } = false;
    }
    public class Directory(IEnvironmentHelper envHelper)
    {
        static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IEnvironmentHelper environmentHelper = envHelper;
        private string m_InputFolder;
        private string m_OutputFolder;
        private string m_LogFolder;

        public Directory() : this(new EnvironmentHelper()) { }

        public string InputFolder
        {
            get
            {
                return m_InputFolder;
            }
            set
            {
                try
                {
                    if (!AppDomain.CurrentDomain.FriendlyName.Contains("SIT.Create") &&
                    !AppDomain.CurrentDomain.FriendlyName.Contains("SIT.Upload"))
                    {
                        var folderAction = new FolderAction();
                        folderAction.ValidateFolderPath(value, environmentHelper);
                        m_InputFolder = value;
                    }
                }
                catch (DirectoryNotFoundException ex)
                {
                    Logger.Error("Input file folder not found", ex);
                    environmentHelper.CallEnvironmentExit(-1);
                }
            }
        }
        public string OutputFolder
        {
            get
            {
                return m_OutputFolder;
            }
            set
            {
                try
                {
                    var folderAction = new FolderAction();
                    m_OutputFolder = value;
                    folderAction.ValidateFolderPath(value, environmentHelper);
                }
                catch (DirectoryNotFoundException)
                {
                    System.IO.Directory.CreateDirectory(m_OutputFolder);
                }
            }
        }

        public string LogFolder
        {
            get
            {
                return m_LogFolder;
            }
            set
            {
                try
                {
                    m_LogFolder = value;
                    var folderAction = new FolderAction();
                    folderAction.ValidateFolderPath(value, environmentHelper);
                }
                catch (DirectoryNotFoundException)
                {
                    System.IO.Directory.CreateDirectory(m_LogFolder);
                }
            }
        }

    }

}
