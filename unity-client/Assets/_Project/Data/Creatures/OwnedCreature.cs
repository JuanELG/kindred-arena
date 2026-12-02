using System;

namespace Kindred.Data
{
    /// <summary>A creature the player owns: which species and at what level.</summary>
    [Serializable]
    public struct OwnedCreature
    {
        public CreatureDefinition Definition;
        public int Level;
    }
}
