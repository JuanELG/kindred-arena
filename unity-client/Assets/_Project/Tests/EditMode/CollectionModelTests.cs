using System.Collections.Generic;
using System.Linq;
using Kindred.Data;
using Kindred.Features.Collection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Kindred.Tests.EditMode
{
    /// <summary>K-02: catalog content, locked/owned entries and stats per level.</summary>
    public sealed class CollectionModelTests
    {
        private readonly List<Object> created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var asset in created) Object.DestroyImmediate(asset);
            created.Clear();
        }

        [Test]
        public void CatalogAsset_HasTwelveDefinitionsWithUniqueIds()
        {
            var guid = AssetDatabase.FindAssets("t:CreatureCatalog").Single();
            var catalog = AssetDatabase.LoadAssetAtPath<CreatureCatalog>(AssetDatabase.GUIDToAssetPath(guid));

            Assert.That(catalog.Creatures, Has.Count.EqualTo(12));
            Assert.That(catalog.Creatures.Select(c => c.Id).Distinct().Count(), Is.EqualTo(12));
        }

        [Test]
        public void Entries_OwnedAreUnlockedAndRestAreLocked()
        {
            var catalog = MakeCatalog(4);
            var owned = new[] { Own(catalog, 1, 3) };

            var model = new CollectionModel(catalog, owned);

            Assert.That(model.Entries, Has.Count.EqualTo(4));
            Assert.That(model.Entries.Count(e => e.IsOwned), Is.EqualTo(1));
            Assert.That(model.Entries[1].IsOwned, Is.True);
            Assert.That(model.Entries[1].Level, Is.EqualTo(3));
            Assert.That(model.Entries[0].IsOwned, Is.False);
        }

        [Test]
        public void Entries_DuplicateOwnedKeepsHighestLevel()
        {
            var catalog = MakeCatalog(2);
            var owned = new[] { Own(catalog, 0, 2), Own(catalog, 0, 5) };

            var model = new CollectionModel(catalog, owned);

            Assert.That(model.Entries[0].Level, Is.EqualTo(5));
        }

        [Test]
        public void Entries_EmptyOwned_AllLocked()
        {
            var model = new CollectionModel(MakeCatalog(3), new List<OwnedCreature>());

            Assert.That(model.Entries.All(e => !e.IsOwned), Is.True);
        }

        [Test]
        public void Constructor_NullCatalog_Throws()
        {
            Assert.Throws<System.ArgumentNullException>(() => new CollectionModel(null, new List<OwnedCreature>()));
        }

        [TestCase(1, 100)]
        [TestCase(2, 110)]
        [TestCase(0, 100)]
        [TestCase(11, 200)]
        public void StatsAt_ScalesBaseStatsByLevel(int level, int expectedHp)
        {
            var definition = MakeDefinition("a", 100);

            Assert.That(definition.StatsAt(level).Hp, Is.EqualTo(expectedHp));
        }

        private CreatureCatalog MakeCatalog(int count)
        {
            var catalog = ScriptableObject.CreateInstance<CreatureCatalog>();
            created.Add(catalog);
            catalog.Configure(Enumerable.Range(0, count).Select(i => MakeDefinition($"c{i}", 100)));
            return catalog;
        }

        private CreatureDefinition MakeDefinition(string id, int hp)
        {
            var definition = ScriptableObject.CreateInstance<CreatureDefinition>();
            created.Add(definition);
            definition.Configure(id, id, Element.Fire, Rarity.Common,
                new CreatureStats { Hp = hp, Attack = 10, Speed = 10 });
            return definition;
        }

        private static OwnedCreature Own(CreatureCatalog catalog, int index, int level) =>
            new OwnedCreature { Definition = catalog.Creatures[index], Level = level };
    }
}
