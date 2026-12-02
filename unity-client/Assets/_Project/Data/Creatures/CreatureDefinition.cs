using UnityEngine;

namespace Kindred.Data
{
    /// <summary>Static data of one creature species. Authored in the editor, never changed at runtime.</summary>
    [CreateAssetMenu(menuName = "Kindred/Creature Definition", fileName = "Creature_")]
    public sealed class CreatureDefinition : ScriptableObject
    {
        // Each level adds 10% of the base stats.
        private const int GrowthPercentPerLevel = 10;

        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private Element element;
        [SerializeField] private Rarity rarity;
        [SerializeField] private CreatureStats baseStats;

        public string Id => id;
        public string DisplayName => displayName;
        public Element Element => element;
        public Rarity Rarity => rarity;
        public CreatureStats BaseStats => baseStats;

        /// <summary>Stats at the given level (level 1 returns the base stats).</summary>
        public CreatureStats StatsAt(int level)
        {
            var factor = 100 + GrowthPercentPerLevel * (Mathf.Max(level, 1) - 1);
            return new CreatureStats
            {
                Hp = baseStats.Hp * factor / 100,
                Attack = baseStats.Attack * factor / 100,
                Speed = baseStats.Speed * factor / 100
            };
        }

#if UNITY_EDITOR
        /// <summary>Lets editor tools and tests build definitions in memory.</summary>
        public void Configure(string newId, string newName, Element newElement, Rarity newRarity, CreatureStats stats)
        {
            id = newId;
            displayName = newName;
            element = newElement;
            rarity = newRarity;
            baseStats = stats;
        }
#endif
    }
}
