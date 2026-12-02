using System;
using System.Collections.Generic;
using Kindred.Data;

namespace Kindred.Features.Collection
{
    /// <summary>Joins the catalog with the player's owned creatures into one entry per species.</summary>
    public sealed class CollectionModel
    {
        private readonly List<CollectionEntry> entries = new List<CollectionEntry>();

        public CollectionModel(CreatureCatalog catalog, IReadOnlyList<OwnedCreature> owned)
        {
            if (catalog == null) throw new ArgumentNullException(nameof(catalog));
            if (owned == null) throw new ArgumentNullException(nameof(owned));

            var levelById = new Dictionary<string, int>();
            foreach (var creature in owned)
            {
                if (creature.Definition == null) continue;
                // A duplicate keeps the highest level.
                levelById.TryGetValue(creature.Definition.Id, out var current);
                levelById[creature.Definition.Id] = Math.Max(current, Math.Max(creature.Level, 1));
            }

            foreach (var definition in catalog.Creatures)
            {
                if (definition == null) continue;
                var isOwned = levelById.TryGetValue(definition.Id, out var level);
                entries.Add(new CollectionEntry(definition, isOwned, level));
            }
        }

        public IReadOnlyList<CollectionEntry> Entries => entries;
    }
}
