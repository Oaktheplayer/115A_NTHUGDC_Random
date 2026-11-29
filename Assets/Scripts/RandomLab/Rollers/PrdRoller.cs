using UnityEngine;

namespace RandomLab
{
    /// <summary>
    /// PRD：失敗越多次，下一次越容易成功；成功之後機率回到最低。
    /// 長期平均跟純隨機一樣，但「連續失敗很多次」和「連續成功很多次」都變少了。
    /// </summary>
    public class PrdRoller : IChanceRoller
    {
        public float NominalChance { get; }

        /// <summary>每多失敗一次，機率增加多少。</summary>
        public float C { get; }

        /// <summary>這是距離上次成功的第幾次嘗試（從 1 開始）。</summary>
        private int attempt = 1;

        public PrdRoller(float chance)
        {
            NominalChance = Mathf.Clamp01(chance);
            C = PrdTable.CFromP(NominalChance);
        }

        /// <summary>這一次實際的成功機率（統計面板會顯示）。</summary>
        public float CurrentChance => Mathf.Min(1f, C * attempt);

        public bool Roll()
        {
            // TODO [RNG-1] PRD
            // 1. 這一次的機率是 C × attempt（上面的 CurrentChance 已經算好了）
            // 2. 中了：attempt 回到 1，回傳 true
            // 3. 沒中：attempt + 1，回傳 false
            if (Random.value < CurrentChance)
            {
                attempt = 1;
                return true;
            }

            attempt++;
            return false;
        }

        public void Reset()
        {
            attempt = 1;
        }
    }
}
