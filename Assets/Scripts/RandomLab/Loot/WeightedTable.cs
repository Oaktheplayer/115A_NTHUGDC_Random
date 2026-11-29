using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random; // System 也有一個 Random，指定用 Unity 的

namespace RandomLab
{
    /// <summary>
    /// 加權隨機：每個結果有一個權重，權重越大越容易抽到。
    /// 權重不用加起來等於 1：機率 = 自己的權重 ÷ 全部權重的總和。
    /// </summary>
    public class WeightedTable<T>
    {
        private readonly List<T> items = new();
        private readonly List<float> weights = new();

        public int Count => items.Count;
        public T ItemAt(int index) => items[index];

        public void Add(T item, float weight)
        {
            items.Add(item);
            weights.Add(Mathf.Max(0f, weight));
        }

        /// <summary>
        /// 抽一個。weightModifier 可以依照目前狀況，把某一項的權重乘上一個倍率（動態加權）。
        /// 沒給就用原本的權重。
        /// </summary>
        public T Pick(Func<T, float> weightModifier = null)
        {
            // TODO [RNG-4] (1/2) 加權抽取
            // 1. 用 EffectiveWeight(i, weightModifier) 算出每一項實際的權重，加總 = total
            // 2. 擲一個 [0, total) 的數 r（Random.value * total）
            // 3. 從第一項開始把權重往上累加，第一個讓累加值 > r 的就是答案
            //    想像把每一項排成一條線、長度是它的權重，然後隨機射一支飛鏢
            float total = 0f;
            for (int i = 0; i < items.Count; i++)
                total += EffectiveWeight(i, weightModifier);

            if (total <= 0f)
                return default;

            float r = Random.value * total;
            float cumulative = 0f;
            for (int i = 0; i < items.Count; i++)
            {
                cumulative += EffectiveWeight(i, weightModifier);
                if (r < cumulative)
                    return items[i];
            }

            return items[items.Count - 1];
        }

        /// <summary>某一項目前的機率（統計面板用，給好的）。</summary>
        public float ChanceOf(int index, Func<T, float> weightModifier = null)
        {
            float total = 0f;
            for (int i = 0; i < items.Count; i++)
                total += EffectiveWeight(i, weightModifier);
            return total <= 0f ? 0f : EffectiveWeight(index, weightModifier) / total;
        }

        private float EffectiveWeight(int index, Func<T, float> weightModifier)
        {
            float w = weights[index];
            if (weightModifier != null)
                w *= Mathf.Max(0f, weightModifier(items[index]));
            return w;
        }
    }
}
