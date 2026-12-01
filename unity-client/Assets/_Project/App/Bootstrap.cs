using Kindred.Core;
using UnityEngine;

namespace Kindred.App
{
    /// <summary>
    /// Composition root of the game. Services are created here and passed to whoever needs them,
    /// so nothing has to be reached through static state.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Bootstrap : MonoBehaviour
    {
        public ServiceScope Services { get; private set; }

        public bool IsComposed => Services != null;

        public void Compose()
        {
            if (IsComposed) return;

            Services = new ServiceScope();
        }

        public void Teardown()
        {
            Services?.Dispose();
            Services = null;
        }

        private void Awake() => Compose();

        private void OnDestroy() => Teardown();
    }
}
