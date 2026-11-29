using System;
using UnityEngine;

namespace RandomLab
{
    /// <summary>
    /// 掛在 Player 上的「備彈」。武器換彈時從這裡扣，扣不到就不會回彈。
    /// 沒有這個元件的角色（敵人）= 無限備彈，跟原本一樣。
    /// infinite 勾起來就回到 Juice 專案的行為（自動無限回彈）。
    /// </summary>
    public class AmmoReserve : MonoBehaviour
    {
        [SerializeField] private bool infinite;
        [SerializeField, Min(0)] private int startAmount = 12;
        [SerializeField, Min(1)] private int maxAmount = 21;

        public int Amount { get; private set; }
        public int MaxAmount => maxAmount;
        public bool Infinite => infinite;
        public float Ratio => infinite ? 1f : (float)Amount / maxAmount;

        public event Action OnChanged;

        private void Awake()
        {
            Amount = Mathf.Min(startAmount, maxAmount);
        }

        public bool TryConsume(int count = 1)
        {
            if (infinite)
                return true;
            if (Amount < count)
                return false;

            Amount -= count;
            OnChanged?.Invoke();
            return true;
        }

        /// <summary>回傳真的補了幾發（滿了就補不進去）。</summary>
        public int Add(int count)
        {
            int before = Amount;
            Amount = Mathf.Min(maxAmount, Amount + Mathf.Max(0, count));
            if (Amount != before)
                OnChanged?.Invoke();
            return Amount - before;
        }
    }
}
