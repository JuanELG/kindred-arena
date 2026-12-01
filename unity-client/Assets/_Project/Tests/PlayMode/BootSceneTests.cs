using System.Collections;
using System.Linq;
using Kindred.App;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Kindred.Tests.PlayMode
{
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
