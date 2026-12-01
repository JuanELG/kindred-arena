using Kindred.Data;

namespace Kindred.Features.Collection
{
    /// <summary>One slot of the Collection screen: a species, locked or owned at some level.</summary>
    public readonly struct CollectionEntry
    {
        public CollectionEntry(CreatureDefinition definition, bool isOwned, int level)
        {
            Definition = definition;
            IsOwned = isOwned;
            Level = level;
        }

        public CreatureDefinition Definition { get; }
        public bool IsOwned { get; }
        public int Level { get; }

        /// <summary>Stats at the owned level. Only meaningful when <see cref="IsOwned"/>.</summary>
        public CreatureStats Stats => Definition.StatsAt(Level);
    }
}
