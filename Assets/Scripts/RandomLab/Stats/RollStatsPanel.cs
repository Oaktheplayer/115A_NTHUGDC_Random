using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RandomLab
{
    /// <summary>
    /// 畫面角落的統計面板。F1 模擬 1000 次、F2 清除、F3 切換模式。
    /// source 沒拖的話，會自動找場景裡第一個 IStatsSource。
    /// </summary>
    public class RollStatsPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;
        [Tooltip("CritRoller 或 LootDropper。空著就自動找。")]
        [SerializeField] private MonoBehaviour source;
        [SerializeField] private int simulateTimes = 1000;

        private IStatsSource stats;

        private void Awake()
        {
            if (text == null)
                text = GetComponentInChildren<TMP_Text>();

            stats = source as IStatsSource;
            if (stats == null)
            {
                foreach (var mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                {
                    if (mb is IStatsSource s)
                    {
                        stats = s;
                        break;
                    }
                }
            }
        }

        private void Update()
        {
            if (stats == null || text == null)
                return;

            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.f1Key.wasPressedThisFrame)
                    stats.Simulate(simulateTimes);
                if (kb.f2Key.wasPressedThisFrame)
                    stats.ResetStats();
                if (kb.f3Key.wasPressedThisFrame)
                    stats.CycleMode();
            }

            text.text = stats.StatsText + $"\n<size=75%><color=#FFE8A0>F1 simulate {simulateTimes}   F2 reset   F3 switch mode</color></size>";
        }
    }
}
