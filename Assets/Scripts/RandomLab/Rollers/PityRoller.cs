using UnityEngine;

namespace RandomLab
{
    /// <summary>
    /// 保底：平常照名義機率擲，但連續失敗到上限時，這一次一定成功。
    /// 跟 PRD 不同：前面的機率完全不變，只有「最後一次」被強制。
    /// </summary>
    public class PityRoller : IChanceRoller
    {
        public float NominalChance { get; }

        /// <summary>第幾次必中（30 = 連續 29 次沒中，第 30 次一定中）。</summary>
        public int PityLimit { get; }

        /// <summary>已經連續失敗幾次。</summary>
        public int FailCount { get; private set; }

        public PityRoller(float chance, int pityLimit)
        {
            NominalChance = Mathf.Clamp01(chance);
            PityLimit = Mathf.Max(1, pityLimit);
        }

        public bool Roll()
        {
            // TODO [RNG-3] 保底
            // 1. 如果這一次是第 PityLimit 次（FailCount + 1 >= PityLimit），直接算中
            // 2. 否則照 NominalChance 擲一次
            // 3. 中了：FailCount 歸零；沒中：FailCount + 1
            bool hit = FailCount + 1 >= PityLimit || Random.value < NominalChance;
            FailCount = hit ? 0 : FailCount + 1;
            return hit;
        }

        public void Reset()
        {
            FailCount = 0;
        }
    }
}
