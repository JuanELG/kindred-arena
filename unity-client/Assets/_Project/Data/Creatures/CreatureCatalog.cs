using System.Collections.Generic;
using UnityEngine;

namespace Kindred.Data
{
    /// <summary>All creature species of the game. One asset, so screens do not search the project for them.</summary>
    [CreateAssetMenu(menuName = "Kindred/Creature Catalog", fileName = "CreatureCatalog")]
    public sealed class CreatureCatalog : ScriptableObject
    {
        [SerializeField] private List<CreatureDefinition> creatures = new List<CreatureDefinition>();

        public IReadOnlyList<CreatureDefinition> Creatures => creatures;

#if UNITY_EDITOR
        /// <summary>Lets editor tools and tests fill the catalog in memory.</summary>
        public void Configure(IEnumerable<CreatureDefinition> definitions)
        {
            creatures = new List<CreatureDefinition>(definitions);
        }
#endif
    }
}
