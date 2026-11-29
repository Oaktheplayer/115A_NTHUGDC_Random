using System.Collections.Generic;
using UnityEngine;

namespace RandomLab
{
    /// <summary>
    /// Shuffle bag：把所有結果放進袋子、洗牌，一個一個抽，抽完再整袋重裝。
    /// 一袋裡每種東西出現的次數是固定的，只有順序是隨機的（Tetris 的 7-bag 就是這樣）。
    /// </summary>
    public class ShuffleBag<T>
    {
        private readonly List<T> contents = new();   // 一整袋原本有什麼（配方）
        private readonly List<T> remaining = new();  // 這一袋還剩什麼

        public int Remaining => remaining.Count;
        public int Size => contents.Count;

        /// <summary>在配方裡放 count 個 item。</summary>
        public void Add(T item, int count = 1)
        {
            for (int i = 0; i < count; i++)
                contents.Add(item);
        }

        public T Next()
        {
            // TODO [RNG-2] (1/2) 抽一個
            // 1. remaining 空了就呼叫 Refill()
            // 2. 拿出 remaining 的最後一個（從尾巴拿，RemoveAt 比較快），回傳它
            if (remaining.Count == 0)
                Refill();

            int last = remaining.Count - 1;
            T item = remaining[last];
            remaining.RemoveAt(last);
            return item;
        }

        public void Refill()
        {
            remaining.Clear();
            remaining.AddRange(contents);

            // TODO [RNG-2] (2/2) 用 Fisher–Yates 洗牌
            // 從最後一格往前走：每一格 i 跟 [0, i] 裡隨機一格交換。
            // 提示：Random.Range(0, i + 1)（int 版本不含上限）
            for (int i = remaining.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (remaining[i], remaining[j]) = (remaining[j], remaining[i]);
            }
        }
    }
}
