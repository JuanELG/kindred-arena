using System;

namespace Kindred.Data
{
    /// <summary>Battle stats. Integers only, so client and server agree exactly.</summary>
    [Serializable]
    public struct CreatureStats
    {
        public int Hp;
        public int Attack;
        public int Speed;
    }
}
