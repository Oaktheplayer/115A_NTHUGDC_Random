using UnityEngine;

namespace RandomLab
{
    /// <summary>純隨機：每一次都是獨立的，跟前面發生什麼事完全無關。</summary>
    public class PureRandomRoller : IChanceRoller
    {
        public float NominalChance { get; }

        public PureRandomRoller(float chance)
        {
            NominalChance = Mathf.Clamp01(chance);
        }

        public bool Roll()
        {
            return Random.value < NominalChance;
        }

        public void Reset() { }
    }
}
