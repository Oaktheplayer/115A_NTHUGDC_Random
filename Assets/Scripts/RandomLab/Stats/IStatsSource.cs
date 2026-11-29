namespace RandomLab
{
    /// <summary>可以顯示在 RollStatsPanel 上的東西（CritRoller、LootDropper）。</summary>
    public interface IStatsSource
    {
        string StatsText { get; }

        /// <summary>不用真的打 n 下，直接在背後擲 n 次，看分布。</summary>
        void Simulate(int times);

        void ResetStats();

        /// <summary>切換到下一種模式（純隨機 → PRD → …），同時清掉統計。</summary>
        void CycleMode();
    }
}
