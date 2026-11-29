using Combat;
using UnityEngine;

namespace RandomLab
{
    /// <summary>
    /// 暴擊關用的木樁：不會動、不會死（血掉到一半就補滿），被打時閃一下、跳出傷害數字。
    /// 需要 Tag = Enemy、Collider2D、Health（Destroy On Death 關掉）。
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class TrainingDummy : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private Color normalHitColor = Color.white;
        [SerializeField] private Color critHitColor = new(1f, 0.85f, 0.1f);
        [SerializeField] private float flashTime = 0.1f;
        [SerializeField] private DamagePopup popupPrefab;

        private Health health;
        private Color baseColor;
        private float flashTimer;
        private int normalDamage = -1;
        private int popupSide = 1;

        private void Awake()
        {
            health = GetComponent<Health>();
            if (sprite == null)
                sprite = GetComponentInChildren<SpriteRenderer>();
            if (sprite != null)
                baseColor = sprite.color;
        }

        private void OnEnable()
        {
            health.OnDamageTaken += HandleDamage;
        }

        private void OnDisable()
        {
            health.OnDamageTaken -= HandleDamage;
        }

        private void HandleDamage(int amount)
        {
            // 第一次被打的傷害當作「普通傷害」，比它大的就是暴擊
            if (normalDamage < 0 || amount < normalDamage)
                normalDamage = amount;
            bool crit = amount > normalDamage;

            if (sprite != null)
            {
                sprite.color = crit ? critHitColor : normalHitColor;
                flashTimer = flashTime;
            }

            if (popupPrefab != null)
            {
                // 位置故意不用 Random：Seed 那章要保證只有暴擊在抽全域 Random
                popupSide = -popupSide;
                Vector3 pos = transform.position + new Vector3(0.3f * popupSide, 0.8f, 0f);
                DamagePopup popup = Instantiate(popupPrefab, pos, Quaternion.identity);
                popup.Show(crit ? $"{amount}!" : amount.ToString(), crit);
            }

            if (health.Value <= health.MaxValue / 2)
                health.TakeHeal(health.MaxValue);
        }

        private void Update()
        {
            if (flashTimer <= 0f || sprite == null)
                return;
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f)
                sprite.color = baseColor;
        }
    }
}
