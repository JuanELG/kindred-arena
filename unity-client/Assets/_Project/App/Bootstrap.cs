using UnityEngine;

namespace Kindred.App
{
    /// <summary>
    /// Composition root of the game: the one place where services are created and handed to the
    /// features that need them, so nothing is reached through static state.
    /// </summary>
    /// <remarks>Services are added in <c>Awake</c> as the stories need them (K-02 onwards).</remarks>
    [DisallowMultipleComponent]
    public sealed class Bootstrap : MonoBehaviour
    {
    }
}
