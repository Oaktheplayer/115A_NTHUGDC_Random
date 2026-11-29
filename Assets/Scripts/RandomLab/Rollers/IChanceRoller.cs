namespace RandomLab
{
    /// <summary>
    /// 「這一次有沒有中？」的共同介面。暴擊、稀有掉落都只認這個介面，
    /// 要換成純隨機、PRD 或保底，只要換一個實作（Strategy 的概念，接續 OOP 那堂）。
    /// 注意：roller 有狀態（計數器），每個使用者要有自己的一份，不要做成共用的 ScriptableObject asset。
    /// </summary>
    public interface IChanceRoller
    {
        /// <summary>名義上的機率（0～1），也就是「顯示給玩家看」的那個數字。</summary>
        float NominalChance { get; }

        /// <summary>擲一次。true = 中了。</summary>
        bool Roll();

        /// <summary>把內部狀態（計數器）歸零。</summary>
        void Reset();
    }
}
