using UnityEngine;

namespace RandomLab
{
    /// <summary>
    /// PRD（Pseudo-Random Distribution）的 C 值（給好的，不用改）。
    /// 距離上次成功的第 N 次嘗試，機率 = C × N。
    /// C 要選得剛好，讓「長期平均」等於名義機率 P。C 沒有公式解，所以用二分搜尋找。
    /// （Dota 2 的暴擊、閃避就是這樣做：P = 25% 時 C ≈ 8.5%）
    /// </summary>
    public static class PrdTable
    {
        /// <summary>給定 C，算出長期平均的成功率。</summary>
        public static float AverageChanceFromC(float c)
        {
            // 期望要幾次才成功 = Σ n × (前 n-1 次都失敗的機率) × (第 n 次成功的機率)
            double expectedTries = 0;
            double failSoFar = 1;
            int maxN = Mathf.CeilToInt(1f / c);
            for (int n = 1; n <= maxN; n++)
            {
                double pn = System.Math.Min(1.0, c * n);
                expectedTries += n * failSoFar * pn;
                failSoFar *= 1 - pn;
            }
            return (float)(1.0 / expectedTries);
        }

        /// <summary>給定名義機率 P，找出 C。</summary>
        public static float CFromP(float p)
        {
            p = Mathf.Clamp(p, 0.0001f, 1f);
            float lo = 0f, hi = p;
            for (int i = 0; i < 40; i++)
            {
                float mid = (lo + hi) * 0.5f;
                if (AverageChanceFromC(mid) < p)
                    lo = mid;
                else
                    hi = mid;
            }
            return (lo + hi) * 0.5f;
        }
    }
}
