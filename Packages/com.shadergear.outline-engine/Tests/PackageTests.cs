using UnityEngine;
using UnityEditor.PackageManager;
using NUnit.Framework;
using System;
using System.IO;
using System.Linq;

namespace SHADERGEAR.OutlineEngine.Tests
{
    public class PackageTests
    {
        const string PACKAGE_NAME = "com.shadergear.outline-engine";

        [Serializable]
        class AdditionalPackageInfo
        {
            public string unity;
        }

        [Test]
        public void IsInstalled()
        {
            var packages = PackageInfo.GetAllRegisteredPackages();
            var package = packages.First(p => p.name == PACKAGE_NAME);

            Assert.NotNull(package);
        }

        [Test]
        public void HasUnityVersion()
        {
            var packages = PackageInfo.GetAllRegisteredPackages();
            var package = packages.First(p => p.name == PACKAGE_NAME);

            var path = Path.Combine(package.assetPath, "package.json");
            var file = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(path);
            var json = JsonUtility.FromJson<AdditionalPackageInfo>(file.text);

            Assert.IsNotEmpty(json.unity);
        }

        [Test]
        public void HasDisplayName()
        {
            var packages = PackageInfo.GetAllRegisteredPackages();
            var package = packages.First(p => p.name == PACKAGE_NAME);

            Assert.IsNotEmpty(package.displayName);
        }

        [Test]
        public void HasDescription()
        {
            var packages = PackageInfo.GetAllRegisteredPackages();
            var package = packages.First(p => p.name == PACKAGE_NAME);

            Assert.IsNotEmpty(package.description);
        }

        [Test]
        public void HasAuthor()
        {
            var packages = PackageInfo.GetAllRegisteredPackages();
            var package = packages.First(p => p.name == PACKAGE_NAME);

            Assert.IsNotEmpty(package.author.name);
            Assert.IsNotEmpty(package.author.url);
            Assert.IsNotEmpty(package.author.email);
        }

        [Test]
        public void HasOnlineDocumentationUrl()
        {
            var packages = PackageInfo.GetAllRegisteredPackages();
            var package = packages.First(p => p.name == PACKAGE_NAME);

            Assert.IsNotEmpty(package.documentationUrl);
        }

        [Test]
        public void HasOfflineDocumentation()
        {
            var packages = PackageInfo.GetAllRegisteredPackages();
            var package = packages.First(p => p.name == PACKAGE_NAME);

            var path = Path.Combine(package.assetPath, "Documentation~");
            var exists = Directory.Exists(path);

            Assert.IsTrue(exists);
        }

        [Test]
        public void HasOnlineChangelogUrl()
        {
            var packages = PackageInfo.GetAllRegisteredPackages();
            var package = packages.First(p => p.name == PACKAGE_NAME);

            Assert.IsNotEmpty(package.changelogUrl);
        }

        [Test]
        public void HasOfflineChangelog()
        {
            var packages = PackageInfo.GetAllRegisteredPackages();
            var package = packages.First(p => p.name == PACKAGE_NAME);

            var path = Path.Combine(package.assetPath, "CHANGELOG.md");
            var exists = UnityEditor.AssetDatabase.AssetPathExists(path);

            Assert.IsTrue(exists);
        }

        [Test]
        public void HasKeywords()
        {
            var packages = PackageInfo.GetAllRegisteredPackages();
            var package = packages.First(p => p.name == PACKAGE_NAME);

            Assert.IsNotEmpty(package.keywords);
        }
    }
}