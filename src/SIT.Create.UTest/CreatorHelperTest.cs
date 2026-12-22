// --------------------------------------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
//  SPDX-License-Identifier: MIT
// -------------------------------------------------------------------------------------------------------------------- 

using CycloneDX.Models;
using Moq;
using NUnit.Framework;
using SIT.APICommunications.Model;
using SIT.Common;
using SIT.Common.Constants;
using SIT.Common.Model;
using SIT.Create.Interfaces;
using SIT.Create.Model;
using SIT.Facade.Interfaces;
using SIT.Services.Interface;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Directory = System.IO.Directory;
using File = System.IO.File;

namespace SIT.Create.UTest
{
    [TestFixture]
    class CreatorHelperTest
    {
        [Test]
        public void Test_GetDownloadUrlNotFoundList()
        {
            //Arrange
            var lstComparisonBomData = new List<ComparisonBomData>()
            {
                new ComparisonBomData()
                {
                    Name="test",
                    DownloadUrl=""
                }
                ,new ComparisonBomData()
                {
                     Name="test",
                },
                new ComparisonBomData()
                {
                     Name="test",
                     DownloadUrl=Dataconstant.DownloadUrlNotFound
                }

            };
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
            {
                { "NPM", new PackageDownloader() },
                { "NUGET", new PackageDownloader() }
            };
            var creatorHelper = new CreatorHelper(_packageDownloderList);
            var actual = creatorHelper.GetDownloadUrlNotFoundList(lstComparisonBomData);

            Assert.That(actual.Count, Is.EqualTo(3));
        }

        [Test]
        public async Task DownloadReleaseAttachmentSource_ForNPMPackage_ReturnSuccess()
        {
            //Arrange
            var lstComparisonBomData = new ComparisonBomData()
            {
                Name = "@angular/animations",
                Version = "4.2.6",
                ReleaseExternalId = "pkg:npm/@angular/animations@4.2.6",
                SourceUrl = "https://github.com/angular/angular.git",
                DownloadUrl = "https://github.com/angular/angular.git"
            };
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
            {
                { "NPM", new PackageDownloader() },
                { "NUGET", new PackageDownloader() }
            };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            //Act
            var attachmentUrlList = await creatorHelper.DownloadReleaseAttachmentSource(lstComparisonBomData);

            //Assert
            Assert.That(attachmentUrlList.ContainsKey("SOURCE"));
        }

        [Test]
        public async Task DownloadReleaseAttachmentSource_ForCargoPackage_ReturnSuccess()
        {
            // Arrange
            var lstComparisonBomData = new ComparisonBomData()
            {
                Name = "adler",
                Version = "1.0.2",
                ReleaseExternalId = "pkg:cargo/adler@1.0.2",
                SourceUrl = "https://github.com/jonas-schievink/adler.git",
                DownloadUrl = "https://github.com/jonas-schievink/adler.git"
            };
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
    {
        { "NPM", new PackageDownloader() }
    };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            // Act
            var attachmentUrlList = await creatorHelper.DownloadReleaseAttachmentSource(lstComparisonBomData);

            // Assert
            Assert.That(attachmentUrlList.ContainsKey("SOURCE"));
        }
        [Test]
        public async Task DownloadReleaseAttachmentSource_ForCargoDownloadPackage_ReturnSuccess()
        {
            // Arrange
            var lstComparisonBomData = new ComparisonBomData()
            {
                Name = "encoding-index-japanese",
                Version = "1.20141219.5",
                ReleaseExternalId = "pkg:cargo/encoding-index-japanese@1.20141219.5",
                SourceUrl = "https://crates.io/api/v1/crates/encoding-index-japanese/1.20141219.5/download",
                DownloadUrl = "https://crates.io/api/v1/crates/encoding-index-japanese/1.20141219.5/download"
            };
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
    {
        { "NPM", new PackageDownloader() }
    };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            // Act
            var attachmentUrlList = await creatorHelper.DownloadReleaseAttachmentSource(lstComparisonBomData);

            // Assert
            Assert.That(attachmentUrlList.ContainsKey("SOURCE"));
        }

        [Test]
        public async Task DownloadReleaseAttachmentSource_ForMavenPackage_WithUnsafeComponentName_SkipsMvnDownloadAndReturnsEmpty()
        {
            // Arrange - a component name containing shell metacharacters must be rejected by
            // the maven coordinate validation, so the mvn download is skipped entirely and no
            // process is started.
            var lstComparisonBomData = new ComparisonBomData()
            {
                Name = "bad;name",
                Version = "1.0.0",
                Group = "com.example",
                ReleaseExternalId = "pkg:maven/com.example/bad;name@1.0.0"
            };
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
            {
                { "NPM", new PackageDownloader() }
            };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            // Act
            var attachmentUrlList = await creatorHelper.DownloadReleaseAttachmentSource(lstComparisonBomData);

            // Assert
            Assert.That(attachmentUrlList, Is.Empty);
        }

        [Test]
        public async Task DownloadReleaseAttachmentSource_ForMavenPackage_WithUnsafeVersion_SkipsMvnDownloadAndReturnsEmpty()
        {
            // Arrange - a version containing shell metacharacters must be rejected
            var lstComparisonBomData = new ComparisonBomData()
            {
                Name = "example",
                Version = "1.0.0 & calc.exe",
                Group = "com.example",
                ReleaseExternalId = "pkg:maven/com.example/example@1.0.0"
            };
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
            {
                { "NPM", new PackageDownloader() }
            };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            // Act
            var attachmentUrlList = await creatorHelper.DownloadReleaseAttachmentSource(lstComparisonBomData);

            // Assert
            Assert.That(attachmentUrlList, Is.Empty);
        }

        [Test]
        public async Task DownloadReleaseAttachmentSource_ForMavenPackage_WithUnsafeGroup_SkipsMvnDownloadAndReturnsEmpty()
        {
            // Arrange - a group containing shell metacharacters must be rejected
            var lstComparisonBomData = new ComparisonBomData()
            {
                Name = "example",
                Version = "1.0.0",
                Group = "com.example | whoami",
                ReleaseExternalId = "pkg:maven/com.example/example@1.0.0"
            };
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
            {
                { "NPM", new PackageDownloader() }
            };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            // Act
            var attachmentUrlList = await creatorHelper.DownloadReleaseAttachmentSource(lstComparisonBomData);

            // Assert
            Assert.That(attachmentUrlList, Is.Empty);
        }

        [Test]
        public async Task DownloadReleaseAttachmentSource_ForMavenPackage_WithEmptyGroup_SkipsMvnDownloadAndReturnsEmpty()
        {
            // Arrange - an empty/whitespace coordinate must be rejected by the maven coordinate
            // validation (IsValidMavenCoordinate returns false for null/whitespace).
            var lstComparisonBomData = new ComparisonBomData()
            {
                Name = "example",
                Version = "1.0.0",
                Group = "   ",
                ReleaseExternalId = "pkg:maven/com.example/example@1.0.0"
            };
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
            {
                { "NPM", new PackageDownloader() }
            };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            // Act
            var attachmentUrlList = await creatorHelper.DownloadReleaseAttachmentSource(lstComparisonBomData);

            // Assert
            Assert.That(attachmentUrlList, Is.Empty);
        }

        [Test]
        public async Task DownloadReleaseAttachmentSource_ForMavenPackage_WithValidCoordinates_RunsMvnDownload()
        {
            // Arrange - all coordinates are valid maven tokens, so validation passes and the mvn
            // download command is actually built and executed (covering the mvn ArgumentList branch).
            // mvn may not be installed in the test environment; the method still completes without
            // throwing and returns an empty list because no source jar is produced.
            var lstComparisonBomData = new ComparisonBomData()
            {
                Name = "example",
                Version = "1.0.0",
                Group = "com.example",
                ReleaseExternalId = "pkg:maven/com.example/example@1.0.0"
            };
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
            {
                { "NPM", new PackageDownloader() }
            };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            // Act
            var attachmentUrlList = await creatorHelper.DownloadReleaseAttachmentSource(lstComparisonBomData);

            // Assert
            Assert.That(attachmentUrlList, Is.Not.Null);
        }

        private static (bool Result, string Url) InvokeTryGetDotNetParentSourceUrl(string parentName, string version)
        {
            var method = typeof(CreatorHelper).GetMethod(
                "TryGetDotNetParentSourceUrl",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            object[] args = { parentName, version, null };
            bool result = (bool)method.Invoke(null, args);
            return (result, (string)args[2]);
        }

        [TestCase(".Net Runtime", "8.0.5", "https://github.com/dotnet/runtime/archive/refs/tags/v8.0.5.zip")]
        [TestCase(".NET WindowsDesktop", "8.0.5", "https://github.com/dotnet/windowsdesktop/archive/refs/tags/v8.0.5.zip")]
        [TestCase("ASP.NET Core", "8.0.5", "https://github.com/dotnet/aspnetcore/archive/refs/tags/v8.0.5.zip")]
        [TestCase("asp.net core", "8.0.5", "https://github.com/dotnet/aspnetcore/archive/refs/tags/v8.0.5.zip")]
        public void TryGetDotNetParentSourceUrl_ForDotNetParent_ReturnsFormattedUrl(string parentName, string version, string expected)
        {
            var (result, url) = InvokeTryGetDotNetParentSourceUrl(parentName, version);

            Assert.That(result, Is.True);
            Assert.That(url, Is.EqualTo(expected));
        }

        [TestCase("Other Parent", "8.0.5")]
        [TestCase(null, "8.0.5")]
        [TestCase(".Net Runtime", "")]
        [TestCase(".Net Runtime", null)]
        public void TryGetDotNetParentSourceUrl_ForNonMatchingInput_ReturnsFalse(string parentName, string version)
        {
            var (result, url) = InvokeTryGetDotNetParentSourceUrl(parentName, version);

            Assert.That(result, Is.False);
            Assert.That(url, Is.Empty);
        }

        [Test]
        public async Task DownloadReleaseAttachmentSource_ForDotNetParentWithEmptyVersion_UsesDefaultDownloader()
        {
            var component = new ComparisonBomData()
            {
                Name = "Microsoft.NETCore.App.Runtime",
                Version = "",
                ParentName = ".Net Runtime",
                ReleaseExternalId = "pkg:nuget/Microsoft.NETCore.App.Runtime@",
                SourceUrl = "https://github.com/dotnet/runtime",
                DownloadUrl = Dataconstant.DownloadUrlNotFound
            };
            var creatorHelper = new CreatorHelper(new Dictionary<string, IPackageDownloader> { { "NPM", new PackageDownloader() } });

            var attachmentUrlList = await creatorHelper.DownloadReleaseAttachmentSource(component);

            Assert.That(attachmentUrlList, Is.Empty);
        }

        private static string InvokeGetParentName(Components item, List<Components> availableComponents)
        {
            var creatorHelper = new CreatorHelper(new Dictionary<string, IPackageDownloader>());
            typeof(CreatorHelper)
                .GetField("componentsAvailableInSw360", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(creatorHelper, availableComponents);
            var method = typeof(CreatorHelper).GetMethod("GetParentName", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (string)method.Invoke(creatorHelper, new object[] { item });
        }

        [Test]
        public void GetParentName_WhenItemHasParentName_ReturnsItemParentName()
        {
            var item = new Components { Name = "pkg", Version = "1.0.0", ParentName = "ASP.NET Core" };
            var available = new List<Components> { new Components { Name = "pkg", Version = "1.0.0", ParentName = ".Net Runtime" } };

            Assert.That(InvokeGetParentName(item, available), Is.EqualTo("ASP.NET Core"));
        }

        [Test]
        public void GetParentName_WhenReleaseExternalIdMatches_ReturnsReleaseParentName()
        {
            var item = new Components { Name = "pkg", Version = "1.0.0", ReleaseExternalId = "pkg:nuget/pkg@1.0.0" };
            var available = new List<Components>
            {
                new Components { Name = "pkg", Version = "", ComponentExternalId = "pkg:nuget/pkg", ReleaseExternalId = "", ParentName = "Component Parent" },
                new Components { Name = "other", Version = "1.0.0", ReleaseExternalId = "PKG:NUGET/PKG@1.0.0", ParentName = ".Net Runtime" }
            };

            Assert.That(InvokeGetParentName(item, available), Is.EqualTo(".Net Runtime"));
        }

        [Test]
        public void GetParentName_WhenNameAndVersionMatch_ReturnsReleaseParentName()
        {
            var item = new Components { Name = " Pkg ", Version = "1.0.0", ReleaseExternalId = "pkg:nuget/pkg@1.0.0" };
            var available = new List<Components>
            {
                new Components { Name = "pkg", Version = "1.0.0", ReleaseExternalId = "", ParentName = ".NET WindowsDesktop" }
            };

            Assert.That(InvokeGetParentName(item, available), Is.EqualTo(".NET WindowsDesktop"));
        }

        [Test]
        public void GetParentName_WhenOnlyComponentMatches_ReturnsComponentParentName()
        {
            var item = new Components { Name = "pkg", Version = "2.0.0", ComponentExternalId = "pkg:nuget/pkg", ReleaseExternalId = "pkg:nuget/pkg@2.0.0" };
            var available = new List<Components>
            {
                new Components { Name = "pkg", Version = "", ComponentExternalId = "pkg:nuget/pkg", ReleaseExternalId = "", ParentName = "ASP.NET Core" }
            };

            Assert.That(InvokeGetParentName(item, available), Is.EqualTo("ASP.NET Core"));
        }

        [Test]
        public void GetParentName_WhenNothingMatches_ReturnsNull()
        {
            var item = new Components { Name = "pkg", Version = "1.0.0", ComponentExternalId = "a", ReleaseExternalId = "b" };
            var available = new List<Components>
            {
                new Components { Name = "other", Version = "1.0.0", ComponentExternalId = "c", ReleaseExternalId = "d", ParentName = ".Net Runtime" },
                new Components { Name = "pkg", Version = "1.0.0", ComponentExternalId = "e", ReleaseExternalId = "f", ParentName = "" }
            };

            Assert.That(InvokeGetParentName(item, available), Is.Null);
        }

        [Test]
        public void GetComponentZipFileName_ReturnsNameDashVersionZip()
        {
            var method = typeof(CreatorHelper).GetMethod("GetComponentZipFileName", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var component = new ComparisonBomData { Name = "Microsoft.NETCore.App.Runtime", Version = "8.0.5" };

            var fileName = (string)method.Invoke(null, new object[] { component });

            Assert.That(fileName, Is.EqualTo("Microsoft.NETCore.App.Runtime-8.0.5.zip"));
        }

        [Test]
        public void GetComponentZipFileName_ReplacesInvalidFileNameCharacters()
        {
            var method = typeof(CreatorHelper).GetMethod("GetComponentZipFileName", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var component = new ComparisonBomData { Name = "a/b", Version = "1.0" };

            var fileName = (string)method.Invoke(null, new object[] { component });

            Assert.That(fileName, Is.EqualTo("a_b-1.0.zip"));
        }

        [Test]
        public async Task SetContentsForComparisonBOM_ForDotNetParent_SetsParentNameAndFormattedUrls()
        {
            var creatorHelper = new CreatorHelper(new Dictionary<string, IPackageDownloader>());
            var bom = new List<Components>
            {
                new Components
                {
                    Name = "Microsoft.NETCore.App.Runtime",
                    Version = "8.0.5",
                    ComponentExternalId = "pkg:nuget/Microsoft.NETCore.App.Runtime",
                    ReleaseExternalId = "pkg:nuget/Microsoft.NETCore.App.Runtime@8.0.5",
                    SourceUrl = "https://github.com/dotnet/runtime",
                    DownloadUrl = "https://github.com/dotnet/runtime.git"
                }
            };
            var available = new List<Components>
            {
                new Components
                {
                    Name = "Microsoft.NETCore.App.Runtime",
                    Version = "8.0.5",
                    ComponentExternalId = "pkg:nuget/Microsoft.NETCore.App.Runtime",
                    ReleaseExternalId = "pkg:nuget/Microsoft.NETCore.App.Runtime@8.0.5",
                    ReleaseLink = string.Empty,
                    ParentName = ".Net Runtime"
                }
            };
            var sw360Service = new Mock<ISW360Service>();
            sw360Service.Setup(x => x.GetAvailableReleasesInSw360(It.IsAny<List<Components>>())).ReturnsAsync(available);
            sw360Service.Setup(x => x.GetReleaseDataOfComponent(It.IsAny<string>())).ReturnsAsync(new ReleasesInfo());

            var data = await creatorHelper.SetContentsForComparisonBOM(bom, sw360Service.Object);

            Assert.That(data, Has.Count.EqualTo(1));
            Assert.That(data[0].ParentName, Is.EqualTo(".Net Runtime"));
            Assert.That(data[0].SourceUrl, Is.EqualTo("https://github.com/dotnet/runtime/archive/refs/tags/v8.0.5.zip"));
            Assert.That(data[0].DownloadUrl, Is.EqualTo("https://github.com/dotnet/runtime/archive/refs/tags/v8.0.5.zip"));
        }

        [Test]
        public async Task SetContentsForComparisonBOM_ForNonDotNetParent_KeepsSourceUrl()
        {
            var creatorHelper = new CreatorHelper(new Dictionary<string, IPackageDownloader>());
            var bom = new List<Components>
            {
                new Components
                {
                    Name = "Newtonsoft.Json",
                    Version = "13.0.1",
                    ComponentExternalId = "pkg:nuget/Newtonsoft.Json",
                    ReleaseExternalId = "pkg:nuget/Newtonsoft.Json@13.0.1",
                    SourceUrl = "https://github.com/JamesNK/Newtonsoft.Json",
                    DownloadUrl = "https://github.com/JamesNK/Newtonsoft.Json.git"
                }
            };
            var sw360Service = new Mock<ISW360Service>();
            sw360Service.Setup(x => x.GetAvailableReleasesInSw360(It.IsAny<List<Components>>())).ReturnsAsync(new List<Components>());
            sw360Service.Setup(x => x.GetReleaseDataOfComponent(It.IsAny<string>())).ReturnsAsync(new ReleasesInfo());

            var data = await creatorHelper.SetContentsForComparisonBOM(bom, sw360Service.Object);

            Assert.That(data, Has.Count.EqualTo(1));
            Assert.That(data[0].SourceUrl, Is.EqualTo("https://github.com/JamesNK/Newtonsoft.Json"));
        }

        private static bool InvokeIsValidMavenCoordinate(string coordinate)
        {
            var method = typeof(CreatorHelper).GetMethod(
                "IsValidMavenCoordinate",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            Assert.That(method, Is.Not.Null, "IsValidMavenCoordinate method not found.");
            return (bool)method.Invoke(null, new object[] { coordinate });
        }

        [Test]
        [TestCase("com.example")]
        [TestCase("maven-dependency-plugin")]
        [TestCase("1.0.0")]
        [TestCase("1.20141219.5")]
        [TestCase("my_artifact-1.0")]
        public void IsValidMavenCoordinate_WithValidCoordinate_ReturnsTrue(string coordinate)
        {
            // Act
            bool result = InvokeIsValidMavenCoordinate(coordinate);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void IsValidMavenCoordinate_WithNullOrWhitespace_ReturnsFalse(string coordinate)
        {
            // Act
            bool result = InvokeIsValidMavenCoordinate(coordinate);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void IsValidMavenCoordinate_WithTooLongCoordinate_ReturnsFalse()
        {
            // Arrange - a coordinate longer than the 256 character limit must be rejected.
            string coordinate = new string('a', 257);

            // Act
            bool result = InvokeIsValidMavenCoordinate(coordinate);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        [TestCase("bad;name")]
        [TestCase("1.0.0 & calc.exe")]
        [TestCase("com.example | whoami")]
        [TestCase("name$(cmd)")]
        [TestCase("a b")]
        [TestCase("name`cmd`")]
        public void IsValidMavenCoordinate_WithUnsafeCharacters_ReturnsFalse(string coordinate)
        {
            // Act
            bool result = InvokeIsValidMavenCoordinate(coordinate);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void Test_WriteCreatorKpiDataToConsole()
        {
            var mock = new Mock<ICreatorHelper>();
            mock.Object.WriteCreatorKpiDataToConsole(new CreatorKpiData());
            mock.Verify(x => x.WriteCreatorKpiDataToConsole(It.IsAny<CreatorKpiData>()), Times.Once);
        }

        [Test]
        public void InitializeSw360ProjectService_ForGivenAppSeetings_ReturnsSw360ServiceObject()
        {
            // Arrange
            CommonAppSettings appSettings = new CommonAppSettings()
            {
                SW360 = new SW360()
                {
                    AuthTokenType = "Token",
                    Token = "uifhiopsjfposddkf[fopefp[ld[p[lfffuhdffdkf",
                    URL = "http://localhost:8090"
                }
            };

            // Act
            ISw360ProjectService sw360ProjectService = CreatorHelper.InitializeSw360ProjectService(appSettings);

            // assert
            Assert.That(sw360ProjectService, Is.Not.Null);
        }

        [Test]
        public void InitializeSw360CreatorService_ForGivenAppSettings_ReturnsSw360Creatorervice()
        {
            // Arrange
            CommonAppSettings appSettings = new CommonAppSettings()
            {
                SW360 = new SW360()
                {
                    AuthTokenType = "Token",
                    Token = "uifhiopsjfposddkf[fopefp[ld[p[lfffuhdffdkf",
                    URL = "http://localhost:8090"
                }
            };

            // Act
            ISw360CreatorService sw360CreatorService = CreatorHelper.InitializeSw360CreatorService(appSettings);

            // assert
            Assert.That(sw360CreatorService, Is.Not.Null);
        }

        [Test]
        public async Task SetContentsForComparisonBOM_ProvidedValidBomDetails_ReturnsListOfComparisonBomData()
        {
            //Arrange
            var debianPatcher = new Mock<IDebianPatcher>();
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>();
            _packageDownloderList.Add("DEBIAN", new DebianPackageDownloader(debianPatcher.Object));
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            ReleasesInfo releasesInfo = new ReleasesInfo();
            releasesInfo.SourceCodeDownloadUrl = "https://snapshot.debian.org/archive/debian/20180915T211528Z/pool/main/a/adduser/adduser_3.118.tar.xz";

            List<Components> componentsAvailableInSw360 = new List<Components>();
            componentsAvailableInSw360.Add(new Components()
            {
                Name = "adduser",
                Version = "3.118",
                ComponentExternalId = "pkg:deb/debian/adduser?arch=source",
                ReleaseExternalId = "pkg:deb/debian/adduser@3.118?arch=source",
                SourceUrl = "https://snapshot.debian.org/archive/debian/20180915T211528Z/pool/main/a/adduser/adduser_3.118.tar.xz",
                DownloadUrl = "https://snapshot.debian.org/archive/debian/20180915T211528Z/pool/main/a/adduser/adduser_3.118.tar.xz"
            });

            List<Components> comparisonBomData = new List<Components>();
            comparisonBomData.Add(new Components()
            {
                Name = "adduser",
                Version = "3.118",
                ComponentExternalId = "pkg:deb/debian/adduser?arch=source",
                ReleaseExternalId = "pkg:deb/debian/adduser@3.118?arch=source",
                SourceUrl = "https://snapshot.debian.org/archive/debian/20180915T211528Z/pool/main/a/adduser/adduser_3.118.tar.xz",
                DownloadUrl = "https://snapshot.debian.org/archive/debian/20180915T211528Z/pool/main/a/adduser/adduser_3.118.tar.xz"
            });
            var iSW360Service = new Mock<ISW360Service>();
            iSW360Service.Setup(x => x.GetAvailableReleasesInSw360(comparisonBomData)).ReturnsAsync(componentsAvailableInSw360);
            iSW360Service.Setup(x => x.GetReleaseDataOfComponent(comparisonBomData[0].ReleaseLink)).ReturnsAsync(releasesInfo);

            //Act
            var data = await creatorHelper.SetContentsForComparisonBOM(comparisonBomData, iSW360Service.Object);

            //Assert
            Assert.That(data.Count > 0);
        }

        [Test]
        public async Task SetContentsForComparisonBOM_ProvidedValidBomDetailsWithSw360InvalidCred_ReturnsEmpty()
        {
            //Arrange
            var debianPatcher = new Mock<IDebianPatcher>();
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
            {
                { "DEBIAN", new DebianPackageDownloader(debianPatcher.Object) }
            };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            ReleasesInfo releasesInfo = new ReleasesInfo();
            releasesInfo.SourceCodeDownloadUrl = "https://snapshot.debian.org/archive/debian/20180915T211528Z/pool/main/a/adduser/adduser_3.118.tar.xz";

            List<Components> componentsAvailableInSw360 = new List<Components>();
            List<Components> comparisonBomData = new List<Components>
            {
                new Components()
                {
                    Name = "adduser",
                    Version = "3.118",
                    ComponentExternalId = "pkg:deb/debian/adduser?arch=source",
                    ReleaseExternalId = "pkg:deb/debian/adduser@3.118?arch=source",
                    SourceUrl = "https://snapshot.debian.org/archive/debian/20180915T211528Z/pool/main/a/adduser/adduser_3.118.tar.xz",
                    DownloadUrl = "https://snapshot.debian.org/archive/debian/20180915T211528Z/pool/main/a/adduser/adduser_3.118.tar.xz"
                }
            };
            var iSW360Service = new Mock<ISW360Service>();

            //Mocking the Sw360 result as Empty with SuccessCode
            HttpResponseMessage responseMessage = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("", Encoding.UTF8)
            };
            var iSW360ApicommunicationFacade = new Mock<ISW360ApicommunicationFacade>();
            iSW360Service.Setup(x => x.GetAvailableReleasesInSw360(comparisonBomData)).ReturnsAsync(componentsAvailableInSw360);
            iSW360Service.Setup(x => x.GetReleaseDataOfComponent(comparisonBomData[0].ReleaseLink)).ReturnsAsync(releasesInfo);

            //Act
            var data = await creatorHelper.SetContentsForComparisonBOM(comparisonBomData, iSW360Service.Object);

            //Assert
            Assert.That(data.Count.Equals(1));
        }

        [Test]
        [TestCase("")]
        [TestCase(null)]
        [TestCase(Dataconstant.SourceUrlNotFound)]
        public async Task SetContentsForComparisonBOM_ForDebianComponentWithoutSourceUrl_FallsBackToSw360SourceCodeDownloadUrl(string sourceUrl)
        {
            //Arrange - snapshot.org lookup yielded no source URL, but SW360 already knows the release's source URL
            var debianPatcher = new Mock<IDebianPatcher>();
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
            {
                { "DEBIAN", new DebianPackageDownloader(debianPatcher.Object) }
            };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            const string releaseLink = "https://sw360.example.com/resource/api/releases/abc123";
            const string sw360SourceUrl = "https://snapshot.debian.org/archive/debian/20180915T211528Z/pool/main/a/adduser/adduser_3.118.tar.xz";
            ReleasesInfo releasesInfo = new ReleasesInfo { SourceCodeDownloadUrl = sw360SourceUrl };

            List<Components> componentsAvailableInSw360 = new List<Components>
            {
                new Components()
                {
                    Name = "adduser",
                    Version = "3.118",
                    ComponentExternalId = "pkg:deb/debian/adduser?arch=source",
                    ReleaseExternalId = "pkg:deb/debian/adduser@3.118?arch=source",
                    ReleaseLink = releaseLink
                }
            };
            List<Components> comparisonBomData = new List<Components>
            {
                new Components()
                {
                    Name = "adduser",
                    Version = "3.118",
                    ComponentExternalId = "pkg:deb/debian/adduser?arch=source",
                    ReleaseExternalId = "pkg:deb/debian/adduser@3.118?arch=source",
                    SourceUrl = sourceUrl,
                    DownloadUrl = Dataconstant.DownloadUrlNotFound
                }
            };
            var iSW360Service = new Mock<ISW360Service>();
            iSW360Service.Setup(x => x.GetAvailableReleasesInSw360(comparisonBomData)).ReturnsAsync(componentsAvailableInSw360);
            iSW360Service.Setup(x => x.GetReleaseDataOfComponent(releaseLink)).ReturnsAsync(releasesInfo);

            //Act
            var data = await creatorHelper.SetContentsForComparisonBOM(comparisonBomData, iSW360Service.Object);

            //Assert
            Assert.That(data, Has.Count.EqualTo(1));
            Assert.That(data[0].SourceUrl, Is.EqualTo(sw360SourceUrl));
            Assert.That(data[0].DownloadUrl, Is.EqualTo(sw360SourceUrl));
        }

        [Test]
        public async Task SetContentsForComparisonBOM_ForDebianComponentWithoutSourceUrl_AndSw360HasNoUrl_KeepsOriginalUrls()
        {
            //Arrange - neither snapshot.org nor SW360 provide a source URL, so the mapper must keep the original values
            var debianPatcher = new Mock<IDebianPatcher>();
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
            {
                { "DEBIAN", new DebianPackageDownloader(debianPatcher.Object) }
            };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            const string releaseLink = "https://sw360.example.com/resource/api/releases/abc123";
            ReleasesInfo releasesInfo = new ReleasesInfo { SourceCodeDownloadUrl = string.Empty };

            List<Components> componentsAvailableInSw360 = new List<Components>
            {
                new Components()
                {
                    Name = "adduser",
                    Version = "3.118",
                    ReleaseExternalId = "pkg:deb/debian/adduser@3.118?arch=source",
                    ReleaseLink = releaseLink
                }
            };
            List<Components> comparisonBomData = new List<Components>
            {
                new Components()
                {
                    Name = "adduser",
                    Version = "3.118",
                    ComponentExternalId = "pkg:deb/debian/adduser?arch=source",
                    ReleaseExternalId = "pkg:deb/debian/adduser@3.118?arch=source",
                    SourceUrl = Dataconstant.SourceUrlNotFound,
                    DownloadUrl = Dataconstant.DownloadUrlNotFound
                }
            };
            var iSW360Service = new Mock<ISW360Service>();
            iSW360Service.Setup(x => x.GetAvailableReleasesInSw360(comparisonBomData)).ReturnsAsync(componentsAvailableInSw360);
            iSW360Service.Setup(x => x.GetReleaseDataOfComponent(releaseLink)).ReturnsAsync(releasesInfo);

            //Act
            var data = await creatorHelper.SetContentsForComparisonBOM(comparisonBomData, iSW360Service.Object);

            //Assert
            Assert.That(data, Has.Count.EqualTo(1));
            Assert.That(data[0].SourceUrl, Is.EqualTo(Dataconstant.SourceUrlNotFound));
            Assert.That(data[0].DownloadUrl, Is.EqualTo(Dataconstant.DownloadUrlNotFound));
        }

        [Test]
        public async Task GetUpdatedComponentsDetails_ProvidedValidBomDetails_ReturnsUpdatedBom()
        {
            //Arrange
            var debianPatcher = new Mock<IDebianPatcher>();
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>();
            _packageDownloderList.Add("DEBIAN", new DebianPackageDownloader(debianPatcher.Object));
            var creatorHelper = new CreatorHelper(_packageDownloderList);
            Bom bom = new Bom()
            {
                Components = new List<Component>()
                {
                    new Component() { Name = "adduser",Version="3.118",BomRef= "pkg:deb/debian/adduser?type=source",Group="",Properties = new List<Property>() }
                }
            };

            List<ComparisonBomData> updatedCompareBomData = new List<ComparisonBomData>();
            updatedCompareBomData.Add(new ComparisonBomData()
            {
                Name = "adduser",
                Version = "3.118"

            });

            List<Components> componentsAvailableInSw360 = new List<Components>();
            componentsAvailableInSw360.Add(new Components()
            {
                Name = "adduser",
                Version = "3.118",
                ComponentExternalId = "pkg:deb/debian/adduser?arch=source",
                ReleaseExternalId = "pkg:deb/debian/adduser@3.118?arch=source",
                SourceUrl = "https://snapshot.debian.org/archive/debian/20180915T211528Z/pool/main/a/adduser/adduser_3.118.tar.xz",
                DownloadUrl = "https://snapshot.debian.org/archive/debian/20180915T211528Z/pool/main/a/adduser/adduser_3.118.tar.xz"
            });

            List<Components> comparisonBomData = new List<Components>();
            comparisonBomData.Add(new Components()
            {
                Name = "adduser",
                Version = "3.118",
                ComponentExternalId = "pkg:deb/debian/adduser?arch=source",
                ReleaseExternalId = "pkg:deb/debian/adduser@3.118?arch=source",
                SourceUrl = "https://snapshot.debian.org/archive/debian/20180915T211528Z/pool/main/a/adduser/adduser_3.118.tar.xz",
                DownloadUrl = "https://snapshot.debian.org/archive/debian/20180915T211528Z/pool/main/a/adduser/adduser_3.118.tar.xz"
            });
            var iSW360Service = new Mock<ISW360Service>();
            iSW360Service.Setup(x => x.GetAvailableReleasesInSw360(comparisonBomData)).ReturnsAsync(componentsAvailableInSw360);

            //Act
            Bom data = await creatorHelper.GetUpdatedComponentsDetails(comparisonBomData, updatedCompareBomData, iSW360Service.Object, bom);

            //Assert
            Assert.That(data.Components[0].Properties.Count > 0);
            iSW360Service.Verify(x => x.GetAvailableReleasesInSw360(comparisonBomData), Times.Once);
        }

        [Test]
        public void GetCreatorKpiData_UpdatedCompareBomData_ReturnsCreatorKpiData()
        {
            //Arrange
            var debianPatcher = new Mock<IDebianPatcher>();
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>();
            _packageDownloderList.Add("DEBIAN", new DebianPackageDownloader(debianPatcher.Object));
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            Program.CreatorStopWatch = new Stopwatch();
            Program.CreatorStopWatch.Start();

            List<ComparisonBomData> updatedCompareBomData = new List<ComparisonBomData>();
            updatedCompareBomData.Add(new ComparisonBomData()
            {
                Name = "adduser",
                Version = "3.118"
            });

            // Use reflection to set the private static property
            var type = typeof(ComponentCreator);
            var prop = type.GetProperty("TotalComponentsFromPackageIdentifier", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            prop.SetValue(null, updatedCompareBomData.Count);

            //Act
            CreatorKpiData data = creatorHelper.GetCreatorKpiData(updatedCompareBomData);

            //Assert
            Assert.That(data.ComponentsReadFromComparisonBOM > 0);
        }

        [Test]
        public void WriteSourceNotFoundListToConsole_GetComparisionBomDatan_ReturnsNothing()
        {
            //Arrange
            CommonAppSettings appSettings = new CommonAppSettings()
            {
                SW360 = new SW360()
                {
                    AuthTokenType = "Token",
                    Token = "uifhiopsjfposddkf[fopefp[ld[p[lfffuhdffdkf",
                    URL = "http://localhost:8090"
                }
            };

            List<ComparisonBomData> compareBomData = new List<ComparisonBomData>();
            compareBomData.Add(new ComparisonBomData()
            {
                Name = "adduser",
                Version = "3.118",
                IsReleaseCreated = Dataconstant.NotCreated
            });
            var debianPatcher = new Mock<IDebianPatcher>();
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>();
            _packageDownloderList.Add("DEBIAN", new DebianPackageDownloader(debianPatcher.Object));
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            //Act
            creatorHelper.WriteSourceNotFoundListToConsole(compareBomData, appSettings);

            //Assert
            Assert.IsTrue(true);
        }

        [Test]
        public async Task DownloadReleaseAttachmentSource_ForPythonPackage_ReturnSuccess()
        {
            //Arrange
            var lstComparisonBomData = new ComparisonBomData()
            {
                Name = "cachecontrol",
                Version = "0.12.11",
                ReleaseExternalId = "pkg:pypi/cachecontrol@0.12.11",
                SourceUrl = "https://files.pythonhosted.org/packages/46/9b/34215200b0c2b2229d7be45c1436ca0e8cad3b10de42cfea96983bd70248/CacheControl-0.12.11.tar.gz",
                DownloadUrl = "https://files.pythonhosted.org/packages/46/9b/34215200b0c2b2229d7be45c1436ca0e8cad3b10de42cfea96983bd70248/CacheControl-0.12.11.tar.gz"
            };
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
            {
                { "PYTHON", new PackageDownloader() }
            };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            //Act
            var attachmentUrlList = await creatorHelper.DownloadReleaseAttachmentSource(lstComparisonBomData);

            //Assert
            Assert.That(attachmentUrlList.ContainsKey("SOURCE"));
        }

        [Test]
        public async Task DownloadReleaseAttachmentSource_ForPythonPackage_ReturnFailure()
        {
            //Arrange
            var lstComparisonBomData = new ComparisonBomData()
            {
                Name = "cachecontrol22",
                Version = "0.12.1122",
                ReleaseExternalId = "pkg:pypi/cachecontrol22@0.12.1122",
                SourceUrl = "https://files.pythonhosted.org/packages/46/9b/34215200b0c2b2229d7be45c1436ca0e8cad3b10de42cfea96983bd70248/CacheControl22-0.12.1122.tar.gz",
                DownloadUrl = "https://files.pythonhosted.org/packages/46/9b/34215200b0c2b2229d7be45c1436ca0e8cad3b10de42cfea96983bd70248/CacheControl22-0.12.1122.tar.gz"
            };
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
            {
                { "PYTHON", new PackageDownloader() }
            };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            //Act
            var attachmentUrlList = await creatorHelper.DownloadReleaseAttachmentSource(lstComparisonBomData);

            //Assert
            Assert.That(attachmentUrlList == null || attachmentUrlList.Count == 0);
        }

        [Test]
        [TestCase("pkg:conan/zlib@1.2.13")]
        [TestCase("pkg:pypi/cachecontrol@0.12.11")]
        public async Task DownloadReleaseAttachmentSource_WithMalformedSourceUrl_HandlesUriFormatExceptionAndReturnsEmpty(string releaseExternalId)
        {
            //Arrange - a source URL that is neither empty nor SourceUrlNotFound but cannot be parsed as a Uri
            const string malformedUrl = "this is not a valid uri";
            var lstComparisonBomData = new ComparisonBomData()
            {
                Name = "malformed",
                Version = "1.0.0",
                ReleaseExternalId = releaseExternalId,
                SourceUrl = malformedUrl,
                DownloadUrl = malformedUrl
            };
            IDictionary<string, IPackageDownloader> _packageDownloderList = new Dictionary<string, IPackageDownloader>
            {
                { "NPM", new PackageDownloader() }
            };
            var creatorHelper = new CreatorHelper(_packageDownloderList);

            //Act
            var attachmentUrlList = await creatorHelper.DownloadReleaseAttachmentSource(lstComparisonBomData);

            //Assert - the UriFormatException is caught and logged; no attachment is produced
            Assert.That(attachmentUrlList, Is.Not.Null);
            Assert.That(attachmentUrlList, Is.Empty);
        }

        [Test]
        [TestCase(Dataconstant.DownloadUrlNotFound, Dataconstant.NotUploaded)]
        [TestCase("", Dataconstant.Uploaded)]
        public void Test_ComponentsWithAndWithOutSourceDownloadUrl(string downloadUrl, string fossologyStatus)
        {
            // Arrange
            var creatorKpiData = new CreatorKpiData();
            var item = new ComparisonBomData();
            item.DownloadUrl = downloadUrl;
            item.FossologyUploadStatus = fossologyStatus;

            // Act
            CreatorHelper.ComponentsWithAndWithOutSourceDownloadUrl(ref creatorKpiData, item);

            // Assert
            Assert.AreEqual(1, creatorKpiData.ComponentsWithoutSourceDownloadUrl);

            if (item.FossologyUploadStatus == Dataconstant.NotUploaded)
            {
                Assert.AreEqual(1, creatorKpiData.ComponentsNotUploadedInFossology);
            }
            if (item.FossologyUploadStatus == Dataconstant.Uploaded)
            {
                Assert.AreEqual(1, creatorKpiData.ComponentsUploadedInFossology);
            }
        }

        [Test]
        [TestCase("download url")]
        public void Test_ComponentsWithAndWithOutSourceDownloadUrl(string downloadUrl)
        {
            // Arrange
            var creatorKpiData = new CreatorKpiData();
            var item = new ComparisonBomData();
            item.DownloadUrl = downloadUrl;

            // Act
            CreatorHelper.ComponentsWithAndWithOutSourceDownloadUrl(ref creatorKpiData, item);

            // Assert
            Assert.AreEqual(1, creatorKpiData.ComponentsWithSourceDownloadUrl);
        }

        [Test]
        [TestCase(Dataconstant.PackageUrlNotFound)]
        public void Test_ComponentsWithAndWithOutPackageDownload_url(string downloadUrl)
        {
            // Arrange
            var creatorKpiData = new CreatorKpiData();
            var item = new ComparisonBomData();
            item.DownloadUrl = downloadUrl;

            // Act
            CreatorHelper.ComponentsWithAndWithOutSourceDownloadUrl(ref creatorKpiData, item);

            // Assert
            Assert.AreEqual(1, creatorKpiData.ComponentsWithoutPackageUrl);
        }

        [Test]
        public void Test_GetReleaseLink_WhenReleaseLinkExists()
        {
            // Arrange
            var componentsAvailableInSw360 = new List<Components>
            {
                new Components { Name = "Component1", Version = "1.0", ReleaseLink = "https://example.com/release1" },
                new Components { Name = "Component2", Version = "2.0", ReleaseLink = "https://example.com/release2" },
                new Components { Name = "Component3", Version = "3.0", ReleaseLink = "https://example.com/release3" }
            };
            var name = "Component2";
            var version = "2.0";
            var expectedReleaseLink = "https://example.com/release2";

            // Act
            var actualReleaseLink = CreatorHelper.GetReleaseLink(componentsAvailableInSw360, name, version);

            // Assert
            Assert.AreEqual(expectedReleaseLink, actualReleaseLink);
        }

        [Test]
        public void Test_GetReleaseLink_WhenReleaseLinkDoesNotExist()
        {
            // Arrange
            var componentsAvailableInSw360 = new List<Components>
            {
                new Components { Name = "Component1", Version = "1.0", ReleaseLink = "https://example.com/release1" },
                new Components { Name = "Component2", Version = "2.0", ReleaseLink = "https://example.com/release2" },
                new Components { Name = "Component3", Version = "3.0", ReleaseLink = "https://example.com/release3" }
            };
            var name = "Component4";
            var version = "4.0";
            var expectedReleaseLink = string.Empty;

            // Act
            var actualReleaseLink = CreatorHelper.GetReleaseLink(componentsAvailableInSw360, name, version);

            // Assert
            Assert.AreEqual(expectedReleaseLink, actualReleaseLink);
        }

        [Test]
        public void Test_GetReleaseLink_WhenReleaseLinkDoesNotExist_versionDebian()
        {
            // Arrange
            var componentsAvailableInSw360 = new List<Components>
            {
                new Components { Name = "Component1", Version = "1.0", ReleaseLink = "https://example.com/release1" },
                new Components { Name = "Component2", Version = "2.0", ReleaseLink = "https://example.com/release2" },
                new Components { Name = "Component3", Version = "3.0", ReleaseLink = "https://example.com/release3" }
            };
            var name = "Component4";
            var version = "4.0+debian";
            var expectedReleaseLink = string.Empty;

            // Act
            var actualReleaseLink = CreatorHelper.GetReleaseLink(componentsAvailableInSw360, name, version);

            // Assert
            Assert.AreEqual(expectedReleaseLink, actualReleaseLink);
        }

        [Test]
        public void Test_GetFossologyUploadStatus_ReturnsCorrectStatus()
        {
            // Arrange
            string componentApprovedStatus = Dataconstant.NotAvailable;

            // Act
            string result = CreatorHelper.GetFossologyUploadStatus(componentApprovedStatus);

            // Assert
            Assert.AreEqual(Dataconstant.NotUploaded, result);
        }

        [Test]
        public void Test_GetFossologyUploadStatus_ReturnsCorrectStatus_WhenComponentApprovedStatusIsNewClearing()
        {
            // Arrange
            string componentApprovedStatus = Dataconstant.NewClearing;

            // Act
            string result = CreatorHelper.GetFossologyUploadStatus(componentApprovedStatus);

            // Assert
            Assert.AreEqual(Dataconstant.NotUploaded, result);
        }

        [Test]
        public void Test_GetFossologyUploadStatus_ReturnsCorrectStatus_WhenComponentApprovedStatusIsAlreadyUploaded()
        {
            // Arrange
            string componentApprovedStatus = Dataconstant.AlreadyUploaded;

            // Act
            string result = CreatorHelper.GetFossologyUploadStatus(componentApprovedStatus);

            // Assert
            Assert.AreEqual(Dataconstant.AlreadyUploaded, result);
        }

        [Test]
        public void Test_GetCreatedStatus_ReturnsCreated()
        {
            // Arrange
            string availabilityStatus = Dataconstant.Available;

            // Act
            string result = CreatorHelper.GetCreatedStatus(availabilityStatus);

            // Assert
            Assert.AreEqual(Dataconstant.Created, result);
        }

        [Test]
        public void Test_GetCreatedStatus_ReturnsNotCreated()
        {
            // Arrange
            string availabilityStatus = Dataconstant.NotAvailable;

            // Act
            string result = CreatorHelper.GetCreatedStatus(availabilityStatus);

            // Assert
            Assert.AreEqual(Dataconstant.NotCreated, result);
        }

        [Test]
        public void Test_GetApprovedStatus_ReturnsClearingState_WhenComponentAndReleaseAreAvailable()
        {
            // Arrange
            var componentAvailabelStatus = Dataconstant.Available;
            var releaseAvailbilityStatus = Dataconstant.Available;
            var releasesInfo = new ReleasesInfo
            {
                ClearingState = "Clearing in progress"
            };

            // Act
            var result = CreatorHelper.GetApprovedStatus(componentAvailabelStatus, releaseAvailbilityStatus, releasesInfo);

            // Assert
            Assert.AreEqual(releasesInfo.ClearingState, result);
        }

        [Test]
        public void Test_GetApprovedStatus_ReturnsNotAvailable_WhenComponentIsNotAvailable()
        {
            // Arrange
            var componentAvailabelStatus = Dataconstant.NotAvailable;
            var releaseAvailbilityStatus = Dataconstant.Available;
            var releasesInfo = new ReleasesInfo
            {
                ClearingState = "Clearing in progress"
            };

            // Act
            var result = CreatorHelper.GetApprovedStatus(componentAvailabelStatus, releaseAvailbilityStatus, releasesInfo);

            // Assert
            Assert.AreEqual(Dataconstant.NotAvailable, result);
        }

        [Test]
        public void Test_GetApprovedStatus_ReturnsNotAvailable_WhenReleaseIsNotAvailable()
        {
            // Arrange
            var componentAvailabelStatus = Dataconstant.Available;
            var releaseAvailbilityStatus = Dataconstant.NotAvailable;
            var releasesInfo = new ReleasesInfo
            {
                ClearingState = "Clearing in progress"
            };

            // Act
            var result = CreatorHelper.GetApprovedStatus(componentAvailabelStatus, releaseAvailbilityStatus, releasesInfo);

            // Assert
            Assert.AreEqual(Dataconstant.NotAvailable, result);
        }

        [Test]
        public void Test_GetApprovedStatus_ReturnsNotAvailable_WhenComponentAndReleaseAreNotAvailable()
        {
            // Arrange
            var componentAvailabelStatus = Dataconstant.NotAvailable;
            var releaseAvailbilityStatus = Dataconstant.NotAvailable;
            var releasesInfo = new ReleasesInfo
            {
                ClearingState = "Clearing in progress"
            };

            // Act
            var result = CreatorHelper.GetApprovedStatus(componentAvailabelStatus, releaseAvailbilityStatus, releasesInfo);

            // Assert
            Assert.AreEqual(Dataconstant.NotAvailable, result);
        }

        [Test]
        public void Test_GetComponentDownloadUrl_WhenReleaseExists()
        {
            // Arrange
            var mapper = new ComparisonBomData
            {
                ReleaseStatus = Dataconstant.Available
            };
            var item = new Components();
            var repoMock = new Mock<IRepository>();
            var releasesInfo = new ReleasesInfo
            {
                SourceCodeDownloadUrl = "https://example.com/sourcecode"
            };

            // Act
            var result = CreatorHelper.GetComponentDownloadUrl(mapper, item, repoMock.Object, releasesInfo);

            // Assert
            Assert.AreEqual(releasesInfo.SourceCodeDownloadUrl, result);
        }

        [Test]
        public void Test_GetMavenDownloadUrl_WhenReleaseExists()
        {
            // Arrange
            var mapper = new ComparisonBomData() { ReleaseStatus = Dataconstant.Available };
            var item = new Components();
            var releasesInfo = new ReleasesInfo
            {
                SourceCodeDownloadUrl = "https://example.com/sourcecode"
            };

            // Act
            var result = CreatorHelper.GetMavenDownloadUrl(mapper, item, releasesInfo);

            // Assert
            Assert.AreEqual(releasesInfo.SourceCodeDownloadUrl, result);
        }

        [Test]
        public void Test_GetMavenDownloadUrl_WhenReleaseDoesNotExist()
        {
            // Arrange
            var mapper = new ComparisonBomData
            {
                ReleaseStatus = "NotAvailable"
            };
            var item = new Components
            {
                Group = "com.example",
                Name = "example",
                Version = "1.0.0"
            };
            var releasesInfo = new ReleasesInfo();

            // Act
            var result = CreatorHelper.GetMavenDownloadUrl(mapper, item, releasesInfo);

            // Assert
            Assert.AreEqual("https://repo.maven.apache.org/maven2/com/example/example/1.0.0/example-1.0.0-sources.jar", result);
        }

        [Test]
        public void Test_GetMavenDownloadUrl_WhenReleaseExistsAndReleasesInfoIsNull_ReturnsEmpty()
        {
            // Arrange
            var mapper = new ComparisonBomData { ReleaseStatus = Dataconstant.Available };
            var item = new Components { Group = "com.example", Name = "example", Version = "1.0.0" };

            // Act
            var result = CreatorHelper.GetMavenDownloadUrl(mapper, item, null);

            // Assert
            Assert.AreEqual(string.Empty, result);
        }

        [Test]
        public void Test_GetMavenDownloadUrl_WhenReleaseExistsAndSourceCodeDownloadUrlIsNull_ReturnsEmpty()
        {
            // Arrange
            var mapper = new ComparisonBomData { ReleaseStatus = Dataconstant.Available };
            var item = new Components { Group = "com.example", Name = "example", Version = "1.0.0" };
            var releasesInfo = new ReleasesInfo { SourceCodeDownloadUrl = null };

            // Act
            var result = CreatorHelper.GetMavenDownloadUrl(mapper, item, releasesInfo);

            // Assert
            Assert.AreEqual(string.Empty, result);
        }

        [Test]
        [TestCase(null)]
        [TestCase("")]
        public void Test_GetMavenDownloadUrl_WhenReleaseDoesNotExistAndGroupIsEmpty_FramesUrlWithoutGroup(string group)
        {
            // Arrange
            var mapper = new ComparisonBomData { ReleaseStatus = "NotAvailable" };
            var item = new Components { Group = group, Name = "example", Version = "1.0.0" };

            // Act
            var result = CreatorHelper.GetMavenDownloadUrl(mapper, item, new ReleasesInfo());

            // Assert
            Assert.AreEqual("https://repo.maven.apache.org/maven2/example/1.0.0/example-1.0.0-sources.jar", result);
        }

        [Test]
        public void Test_GetMavenDownloadUrl_WhenReleaseDoesNotExistAndGroupHasMultipleSegments_ConvertsDotsToSlashes()
        {
            // Arrange
            var mapper = new ComparisonBomData { ReleaseStatus = "NotAvailable" };
            var item = new Components { Group = "org.springframework.hateoas", Name = "spring-hateoas", Version = "3.2.0" };

            // Act
            var result = CreatorHelper.GetMavenDownloadUrl(mapper, item, null);

            // Assert
            Assert.AreEqual("https://repo.maven.apache.org/maven2/org/springframework/hateoas/spring-hateoas/3.2.0/spring-hateoas-3.2.0-sources.jar", result);
        }
        [Test]
        public void Test_GetAttachmentUrlListForMvn()
        {
            // Arrange
            string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            string outFolder = Path.GetDirectoryName(exePath);
            string localPathforDownload = Path.GetFullPath(Path.Combine(outFolder, "..", "..", "src", "SIT.Create.UTest", "SITCreateUTFiles")) + Path.DirectorySeparatorChar;

            var component = new ComparisonBomData
            {
                Name = "TestComponent",
                Version = "1.0"
            };
            var attachmentUrlList = new Dictionary<string, string>();

            // Act
            CreatorHelper.GetAttachmentUrlListForMvn(localPathforDownload, component, ref attachmentUrlList);

            // Assert
            Assert.IsTrue(attachmentUrlList.ContainsKey("SOURCE"));
            Assert.AreEqual($"{localPathforDownload}{component.Name}-{component.Version}-sources.jar", attachmentUrlList["SOURCE"]);
        }
        [Test]
        public void ConvertZipToTarGzIfNeeded_WhenZipFileExists_CreatesTarGzAndReturnsPath()
        {
            // Arrange
            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);
            string zipFileName = "testfile.zip";
            string zipFilePath = Path.Combine(tempDir, zipFileName);
            string tarGzFilePath = Path.ChangeExtension(zipFilePath, FileConstant.TargzFileExtension);

            // Create a dummy zip file
            File.WriteAllText(zipFilePath, "dummy content");

            // Act
            string resultPath = typeof(CreatorHelper)
                .GetMethod("ConvertZipToTarGzIfNeeded", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                .Invoke(null, new object[] { zipFilePath }) as string;

            // Assert
            Assert.AreEqual(tarGzFilePath, resultPath, "Returned path should be the .tar.gz file path.");
            Assert.IsTrue(File.Exists(tarGzFilePath), ".tar.gz file should be created.");
            Assert.IsTrue(File.Exists(zipFilePath), ".zip file should still exist.");

            // Cleanup
            File.Delete(zipFilePath);
            File.Delete(tarGzFilePath);
            Directory.Delete(tempDir);
        }

        [Test]
        public async Task SetContentsForComparisonBOM_WithMixedChocoAndOtherComponents_ProcessesNormally()
        {
            // Arrange
            var debianPatcher = new Mock<IDebianPatcher>();
            IDictionary<string, IPackageDownloader> packageDownloaderList = new Dictionary<string, IPackageDownloader>
            {
                { "DEBIAN", new DebianPackageDownloader(debianPatcher.Object) }
            };
            var creatorHelper = new CreatorHelper(packageDownloaderList);

            var mixedComponents = new List<Components>
            {
                new Components
                {
                    Name = "7zip",
                    Version = "19.0.0",
                    ProjectType = "CHOCO",
                    ComponentExternalId = "pkg:choco/7zip",
                    ReleaseExternalId = "pkg:choco/7zip@19.0.0"
                },
                new Components
                {
                    Name = "adduser",
                    Version = "3.118",
                    ProjectType = "DEBIAN",
                    ComponentExternalId = "pkg:deb/debian/adduser",
                    ReleaseExternalId = "pkg:deb/debian/adduser@3.118"
                }
            };

            var sw360Service = new Mock<ISW360Service>();
            sw360Service.Setup(x => x.GetAvailableReleasesInSw360(It.IsAny<List<Components>>()))
                       .ReturnsAsync(new List<Components>());
            sw360Service.Setup(x => x.GetDuplicateComponentsByPurlId())
                       .Returns(new List<Components>());

            // Act
            var result = await creatorHelper.SetContentsForComparisonBOM(mixedComponents, sw360Service.Object);

            // Assert
            Assert.That(result.Count, Is.EqualTo(2));
            // SW360 service should be called for mixed components
            sw360Service.Verify(x => x.GetAvailableReleasesInSw360(It.IsAny<List<Components>>()), Times.Once);
        }

        [Test]
        public void WriteSourceNotFoundListToConsole_WithChocoComponents_SkipsActionItemTable()
        {
            // Arrange
            CommonAppSettings appSettings = new CommonAppSettings
            {
                SW360 = new SW360
                {
                    URL = "http://localhost:8090"
                }
            };

            var chocoComparisonData = new List<ComparisonBomData>
            {
                new ComparisonBomData
                {
                    Name = "7zip",
                    Version = "19.0.0",
                    ComponentStatus = "Not Processed for CHOCO",
                    ReleaseStatus = "Not Processed for CHOCO",
                    DownloadUrl = Dataconstant.DownloadUrlNotFound
                }
            };

            IDictionary<string, IPackageDownloader> packageDownloaderList = new Dictionary<string, IPackageDownloader>();
            var creatorHelper = new CreatorHelper(packageDownloaderList);

            // Act & Assert - Should not throw any exceptions or show action item tables
            Assert.DoesNotThrow(() => creatorHelper.WriteSourceNotFoundListToConsole(chocoComparisonData, appSettings));
        }
    }
}