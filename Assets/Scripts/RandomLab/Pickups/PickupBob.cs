using UnityEngine;

namespace RandomLab
{
    /// <summary>掉落物上下輕輕浮動，比較看得出來「可以撿」。（純裝飾）</summary>
    public class PickupBob : MonoBehaviour
    {
        [SerializeField] private float amplitude = 0.08f;
        [SerializeField] private float speed = 4f;

        private Vector3 basePosition;
        private float phase;

        private void Start()
        {
            basePosition = transform.position;
            // 用位置當相位，不抽 Random（避免干擾 Seed 示範）
            phase = basePosition.x * 1.7f + basePosition.y;
        }

        private void Update()
        {
            transform.position = basePosition + Vector3.up * (Mathf.Sin(Time.time * speed + phase) * amplitude);
        }
    }
}
