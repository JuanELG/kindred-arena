using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Kindred.Tests.PlayMode
{
    /// <summary>K-02 acceptance: the Boot scene shows 12 cards and tapping an owned one shows its stats.</summary>
    public sealed class CollectionScreenTests
    {
        private VisualElement root;

        [UnitySetUp]
        public IEnumerator LoadBoot()
        {
            yield return SceneManager.LoadSceneAsync("Boot", LoadSceneMode.Single);
            yield return null;
            root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        }

        [Test]
        public void Collection_ShowsTwelveCards_OwnedEnabledAndRestLocked()
        {
            var cards = root.Query<Button>().Where(b => b.name.StartsWith("card-")).ToList();

            Assert.That(cards, Has.Count.EqualTo(12));
            Assert.That(cards.Count(c => c.enabledSelf), Is.GreaterThan(0));
            Assert.That(cards.Count(c => !c.enabledSelf), Is.GreaterThan(0));
            Assert.That(cards.Where(c => !c.enabledSelf).All(c => c.text.Contains("Locked")), Is.True);
        }

        [Test]
        public void Tap_OwnedCreature_ShowsLevelAndStats()
        {
            var card = root.Query<Button>().Where(b => b.name.StartsWith("card-") && b.enabledSelf).First();

            using (var submit = NavigationSubmitEvent.GetPooled())
            {
                submit.target = card;
                card.SendEvent(submit);
            }

            var detail = root.Q<Label>("detail").text;
            Assert.That(detail, Does.Contain("Lv").And.Contain("HP").And.Contain("ATK").And.Contain("SPD"));
        }
    }
}
