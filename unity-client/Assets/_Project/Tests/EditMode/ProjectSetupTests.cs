using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Kindred.Tests.EditMode
{
    /// <summary>Checks the K-01 structure: one assembly definition per folder and the mobile build target.</summary>
    public sealed class ProjectSetupTests
    {
        [TestCase("Core")]
        [TestCase("Api")]
        [TestCase("Features")]
        [TestCase("Data")]
        [TestCase("Tests")]
        public void ProjectFolder_HasAssemblyDefinition(string folder)
        {
            var path = Path.Combine(Application.dataPath, "_Project", folder);

            var definitions = Directory.GetFiles(path, "*.asmdef", SearchOption.AllDirectories);

            Assert.That(definitions, Is.Not.Empty);
        }

        [Test]
        public void AndroidBuild_UsesIl2CppAndArm64Only()
        {
            var backend = PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android);
            var architectures = PlayerSettings.Android.targetArchitectures;

            Assert.That(backend, Is.EqualTo(ScriptingImplementation.IL2CPP));
            Assert.That(architectures, Is.EqualTo(AndroidArchitecture.ARM64));
        }
    }
}
