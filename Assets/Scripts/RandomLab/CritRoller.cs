using System.Text;
using UnityEngine;

namespace RandomLab
{
    /// <summary>
    /// 掛在 Player 上。RangedWeapon 開槍時會問它「這一發有沒有暴擊」。
    /// Inspector 切換純隨機／PRD，名義機率一樣，比較兩種的連續失敗。
    /// </summary>
    public class CritRoller : MonoBehaviour, IStatsSource
    {
        public enum Mode
        {
            PureRandom,
            Prd
        }

        [SerializeField] private Mode mode = Mode.PureRandom;
        [SerializeField, Range(0f, 1f)] private float critChance = 0.25f;
        [SerializeField, Min(1f)] private float damageMultiplier = 2f;

        private IChanceRoller roller;
        private readonly RollStats stats = new();

        public float DamageMultiplier => damageMultiplier;

        private void Awake()
        {
            BuildRoller();
        }

        private void OnValidate()
        {
            // Play 中在 Inspector 改模式或機率，也會馬上換掉 roller
            if (Application.isPlaying)
            {
                BuildRoller();
                stats.Clear();
            }
        }

        private void BuildRoller()
        {
            roller = mode switch
            {
                Mode.Prd => new PrdRoller(critChance),
                _ => new PureRandomRoller(critChance)
            };
        }

        /// <summary>RangedWeapon 每開一槍呼叫一次。</summary>
        public bool RollCrit()
        {
            bool crit = roller.Roll();
            stats.Record(crit);
            return crit;
        }

        public string StatsText
        {
            get
            {
                var sb = new StringBuilder();
                sb.AppendLine($"<b>CRIT — {mode}</b>");
                if (roller is PrdRoller prd)
                    sb.AppendLine($"C = {prd.C:P2}   next shot: {prd.CurrentChance:P1}");
                stats.AppendTo(sb, critChance);
                return sb.ToString();
            }
        }

        public void Simulate(int times)
        {
            for (int i = 0; i < times; i++)
                RollCrit();
        }

        public void ResetStats()
        {
            stats.Clear();
            roller.Reset();
        }

        public void CycleMode()
        {
            mode = mode == Mode.PureRandom ? Mode.Prd : Mode.PureRandom;
            BuildRoller();
            stats.Clear();
        }
    }
}
