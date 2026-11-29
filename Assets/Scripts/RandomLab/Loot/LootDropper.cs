using System;
using System.Collections.Generic;
using System.Text;
using Combat;
using Juice;
using UnityEngine;

namespace RandomLab
{
    public enum LootKind
    {
        Nothing,
        Ammo,
        Health
    }

    [Serializable]
    public class LootEntry
    {
        public LootKind kind;
        [Tooltip("Nothing 就留空")]
        public GameObject prefab;
        [Tooltip("Shuffle bag 模式：一袋裡放幾個")]
        [Min(0)] public int bagCount = 1;
        [Tooltip("純隨機／動態加權模式：權重")]
        [Min(0f)] public float weight = 1f;
    }

    /// <summary>
    /// 場景裡放一個。聽 EnemyKilledChannel（上一堂的 Event Bus），敵人死掉就在那個位置決定要掉什麼。
    /// 1. 一般掉落：純隨機／Shuffle bag／動態加權，三選一
    /// 2. 稀有武器：另外擲一次，可以選純隨機或保底
    /// </summary>
    public class LootDropper : MonoBehaviour, IStatsSource
    {
        public enum DropMode
        {
            PureRandom,
            ShuffleBag,
            DynamicWeighted
        }

        public enum RareMode
        {
            Off,
            PureRandom,
            Pity
        }

        [SerializeField] private EnemyKilledChannel channel;

        [Header("一般掉落")]
        [SerializeField] private DropMode dropMode = DropMode.ShuffleBag;
        [SerializeField] private List<LootEntry> entries = new()
        {
            new LootEntry { kind = LootKind.Ammo, bagCount = 4, weight = 4f },
            new LootEntry { kind = LootKind.Health, bagCount = 1, weight = 1f },
            new LootEntry { kind = LootKind.Nothing, bagCount = 5, weight = 5f },
        };
        [Tooltip("動態加權：缺得越多，權重最多變成 (1 + 這個值) 倍")]
        [SerializeField, Min(0f)] private float dynamicStrength = 2f;

        [Header("稀有武器")]
        [SerializeField] private RareMode rareMode = RareMode.Off;
        [SerializeField] private GameObject rarePrefab;
        [SerializeField, Range(0f, 1f)] private float rareChance = 0.05f;
        [SerializeField, Min(1)] private int pityLimit = 30;

        [Header("其他")]
        [SerializeField] private float scatter = 0.3f;

        private ShuffleBag<LootEntry> bag;
        private WeightedTable<LootEntry> table;
        private IChanceRoller rareRoller;

        private AmmoReserve playerAmmo;
        private Health playerHealth;

        // 統計
        private int kills;
        private readonly Dictionary<LootKind, int> counts = new();
        private int killsSinceAmmo;
        private int longestAmmoDrought;
        private readonly RollStats rareStats = new();

        private void Awake()
        {
            Build();
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerAmmo = player.GetComponentInChildren<AmmoReserve>();
                playerHealth = player.GetComponent<Health>();
            }
        }

        private void OnEnable()
        {
            if (channel != null)
                channel.OnRaised += HandleEnemyKilled;
        }

        private void OnDisable()
        {
            if (channel != null)
                channel.OnRaised -= HandleEnemyKilled;
        }

        private void Build()
        {
            bag = new ShuffleBag<LootEntry>();
            table = new WeightedTable<LootEntry>();
            foreach (var e in entries)
            {
                bag.Add(e, e.bagCount);
                table.Add(e, e.weight);
            }

            rareRoller = rareMode switch
            {
                RareMode.Pity => new PityRoller(rareChance, pityLimit),
                RareMode.PureRandom => new PureRandomRoller(rareChance),
                _ => null
            };
        }

        private void HandleEnemyKilled(Vector3 position, EnemyData data)
        {
            LootEntry drop = RollDrop();
            if (drop != null && drop.prefab != null)
                Spawn(drop.prefab, position);

            if (RollRare() && rarePrefab != null)
                Spawn(rarePrefab, position);
        }

        private LootEntry RollDrop()
        {
            LootEntry drop = dropMode switch
            {
                DropMode.ShuffleBag => bag.Next(),
                DropMode.DynamicWeighted => table.Pick(DynamicMultiplier),
                _ => table.Pick()
            };
            Record(drop != null ? drop.kind : LootKind.Nothing);
            return drop;
        }

        private bool RollRare()
        {
            if (rareRoller == null)
                return false;
            bool hit = rareRoller.Roll();
            rareStats.Record(hit);
            return hit;
        }

        /// <summary>
        /// 動態加權：依照玩家「現在缺什麼」調整權重倍率。
        /// </summary>
        private float DynamicMultiplier(LootEntry entry)
        {
            // TODO [RNG-4] (2/2) 依玩家狀態調整權重
            // 缺得越多（比例越低），倍率越高：倍率 = 1 + dynamicStrength × (1 - 目前比例)
            // - Ammo：比例 = AmmoRatio（備彈 / 備彈上限）
            // - Health：比例 = HealthRatio（血量 / 最大血量）
            // - 其他（Nothing）：倍率 1
            return entry.kind switch
            {
                LootKind.Ammo => 1f + dynamicStrength * (1f - AmmoRatio),
                LootKind.Health => 1f + dynamicStrength * (1f - HealthRatio),
                _ => 1f
            };
        }

        private float AmmoRatio => playerAmmo != null ? playerAmmo.Ratio : 1f;
        private float HealthRatio => playerHealth != null && playerHealth.MaxValue > 0
            ? (float)playerHealth.Value / playerHealth.MaxValue
            : 1f;

        private void Spawn(GameObject prefab, Vector3 position)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * scatter;
            Instantiate(prefab, position + (Vector3)offset, Quaternion.identity);
        }

        private void Record(LootKind kind)
        {
            kills++;
            counts.TryGetValue(kind, out int c);
            counts[kind] = c + 1;

            if (kind == LootKind.Ammo)
                killsSinceAmmo = 0;
            else
            {
                killsSinceAmmo++;
                if (killsSinceAmmo > longestAmmoDrought)
                    longestAmmoDrought = killsSinceAmmo;
            }
        }

        // ───── 統計面板 ─────

        public string StatsText
        {
            get
            {
                var sb = new StringBuilder();
                sb.AppendLine($"<b>LOOT — {dropMode}</b>");
                if (dropMode == DropMode.ShuffleBag)
                    sb.AppendLine($"Bag: {bag.Remaining}/{bag.Size} left");
                if (dropMode == DropMode.DynamicWeighted)
                    sb.AppendLine($"Ammo {AmmoRatio:P0}  HP {HealthRatio:P0}  strength {dynamicStrength}");

                sb.AppendLine($"Kills: {kills}");
                for (int i = 0; i < table.Count; i++)
                {
                    LootEntry e = table.ItemAt(i);
                    counts.TryGetValue(e.kind, out int c);
                    float chance = dropMode switch
                    {
                        DropMode.ShuffleBag => bag.Size == 0 ? 0f : (float)e.bagCount / bag.Size,
                        DropMode.DynamicWeighted => table.ChanceOf(i, DynamicMultiplier),
                        _ => table.ChanceOf(i)
                    };
                    float actual = kills == 0 ? 0f : (float)c / kills;
                    sb.AppendLine($"  {e.kind,-7} {c,4}   now {chance:P0}   actual {actual:P1}");
                }
                sb.AppendLine($"Longest kills w/o ammo: <b>{longestAmmoDrought}</b>  (now {killsSinceAmmo})");

                if (rareRoller != null)
                {
                    sb.AppendLine();
                    sb.AppendLine($"<b>RARE — {rareMode}</b>" + (rareRoller is PityRoller p ? $"   pity {p.FailCount}/{p.PityLimit - 1}" : ""));
                    rareStats.AppendTo(sb, rareChance);
                }
                return sb.ToString();
            }
        }

        public void Simulate(int times)
        {
            for (int i = 0; i < times; i++)
            {
                RollDrop();
                RollRare();
            }
        }

        public void ResetStats()
        {
            kills = killsSinceAmmo = longestAmmoDrought = 0;
            counts.Clear();
            rareStats.Clear();
            Build();
        }

        public void CycleMode()
        {
            dropMode = (DropMode)(((int)dropMode + 1) % 3);
            ResetStats();
        }
    }
}
