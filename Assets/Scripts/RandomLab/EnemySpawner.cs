using System.Collections.Generic;
using Enemy;
using UnityEngine;

namespace RandomLab
{
    /// <summary>
    /// 掉落關卡要殺很多隻：每隔幾秒在玩家周圍補一隻，場上最多 maxAlive 隻。
    /// 開著的時候會關掉「全部殺光就贏」。
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private List<EnemyController> prefabs = new();
        [SerializeField, Min(0.1f)] private float interval = 2.5f;
        [SerializeField, Min(1)] private int maxAlive = 4;
        [SerializeField] private float minDistance = 5f;
        [SerializeField] private float maxDistance = 8f;
        [Tooltip("敵人只會生在這個範圍裡（以 Spawner 為中心）")]
        [SerializeField] private Vector2 areaSize = new(16f, 9f);

        private readonly List<EnemyController> alive = new();
        private Transform player;
        private float timer;

        private void Awake()
        {
            timer = interval - 1f; // 開場 1 秒後出第一隻
        }

        private void OnEnable()
        {
            EnemyRegistry.WinEnabled = false;
        }

        private void OnDisable()
        {
            EnemyRegistry.WinEnabled = true;
        }

        private void Start()
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
                player = p.transform;
        }

        private void Update()
        {
            alive.RemoveAll(e => e == null);
            if (prefabs.Count == 0 || alive.Count >= maxAlive)
                return;

            timer += Time.deltaTime;
            if (timer < interval)
                return;
            timer = 0f;

            EnemyController prefab = prefabs[Random.Range(0, prefabs.Count)];
            EnemyController enemy = Instantiate(prefab, PickPosition(), Quaternion.identity);
            alive.Add(enemy);
        }

        private Vector3 PickPosition()
        {
            Vector2 center = transform.position;
            Vector2 half = areaSize * 0.5f;
            Vector2 origin = player != null ? (Vector2)player.position : center;

            for (int i = 0; i < 10; i++)
            {
                Vector2 pos = origin + Random.insideUnitCircle.normalized * Random.Range(minDistance, maxDistance);
                if (Mathf.Abs(pos.x - center.x) <= half.x && Mathf.Abs(pos.y - center.y) <= half.y)
                    return pos;
            }

            return center + new Vector2(Random.Range(-half.x, half.x), Random.Range(-half.y, half.y));
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(transform.position, areaSize);
        }
    }
}
