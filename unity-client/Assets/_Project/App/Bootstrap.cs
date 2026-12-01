using System.Collections.Generic;
using Kindred.Data;
using Kindred.Features.Collection;
using UnityEngine;

namespace Kindred.App
{
    /// <summary>
    /// Composition root of the game: the one place where services are created and handed to the
    /// features that need them, so nothing is reached through static state.
    /// </summary>
    /// <remarks>Services are added in <c>Awake</c> as the stories need them.</remarks>
    [DisallowMultipleComponent]
    public sealed class Bootstrap : MonoBehaviour
    {
        [SerializeField] private CreatureCatalog catalog;
        // Local stand-in for the server collection until IGameApi arrives (K-05).
        [SerializeField] private List<OwnedCreature> ownedCreatures = new List<OwnedCreature>();
        [SerializeField] private CollectionScreen collectionScreen;

        private void Awake()
        {
            if (catalog == null || collectionScreen == null)
            {
                Debug.LogError("Bootstrap needs a catalog and a collection screen.", this);
                return;
            }

            collectionScreen.Show(new CollectionModel(catalog, ownedCreatures));
        }
    }
}
