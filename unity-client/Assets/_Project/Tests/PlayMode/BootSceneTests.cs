using System.Collections;
using System.Linq;
using Kindred.App;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Kindred.Tests.PlayMode
{
    /// <summary>Checks that the Boot scene, the entry point of the game, holds exactly one <c>Bootstrap</c>.</summary>
    public sealed class BootSceneTests
    {
        [UnityTest]
        public IEnumerator BootScene_OnLoad_HasSingleBootstrap()
        {
            yield return SceneManager.LoadSceneAsync("Boot", LoadSceneMode.Single);

            var bootstraps = SceneManager.GetActiveScene().GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Bootstrap>())
                .ToArray();

            Assert.That(bootstraps, Has.Length.EqualTo(1));
        }
    }
}
