using System.Text;

namespace RandomLab
{
    /// <summary>
    /// 記錄一連串「中／沒中」：總次數、實際機率、最長連續失敗、最長連續成功。
    /// 這堂課的重點不是平均值（平均大家都一樣），而是「連續」——玩家記得的是那一串。
    /// </summary>
    public class RollStats
    {
        public int Total { get; private set; }
        public int Hits { get; private set; }
        public int CurrentFailStreak { get; private set; }
        public int LongestFailStreak { get; private set; }
        public int CurrentHitStreak { get; private set; }
        public int LongestHitStreak { get; private set; }

        public float ActualChance => Total == 0 ? 0f : (float)Hits / Total;

        private readonly StringBuilder history = new();
        private const int HistoryLength = 30;

        /// <summary>最近 30 次的結果，X = 中、- = 沒中（Seed 那章用來對照兩次是不是一樣）。</summary>
        public string History => history.ToString();

        public void Record(bool hit)
        {
            history.Append(hit ? 'X' : '-');
            if (history.Length > HistoryLength)
                history.Remove(0, history.Length - HistoryLength);

            Total++;
            if (hit)
            {
                Hits++;
                CurrentFailStreak = 0;
                CurrentHitStreak++;
                if (CurrentHitStreak > LongestHitStreak)
                    LongestHitStreak = CurrentHitStreak;
            }
            else
            {
                CurrentHitStreak = 0;
                CurrentFailStreak++;
                if (CurrentFailStreak > LongestFailStreak)
                    LongestFailStreak = CurrentFailStreak;
            }
        }

        public void Clear()
        {
            Total = Hits = CurrentFailStreak = LongestFailStreak = CurrentHitStreak = LongestHitStreak = 0;
            history.Clear();
        }

        public void AppendTo(StringBuilder sb, float nominalChance)
        {
            sb.AppendLine($"Rolls: {Total}   Hits: {Hits}");
            sb.AppendLine($"Shown: {nominalChance:P0}   Actual: {ActualChance:P1}");
            sb.AppendLine($"Longest miss streak: <b>{LongestFailStreak}</b>   (now {CurrentFailStreak})");
            sb.AppendLine($"Longest hit streak: {LongestHitStreak}");
            sb.AppendLine($"<mspace=0.6em>{History}</mspace>");
        }
    }
}
