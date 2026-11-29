using UnityEngine;
using UnityEngine.Events;

namespace RandomLab
{
    /// <summary>
    /// 碰到就撿起來的掉落物（Trigger Collider）。子類別決定撿到要做什麼。
    /// Apply 回傳 false（例如血已經滿了）就不會被撿走，留在地上。
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public abstract class ContactPickup : MonoBehaviour
    {
        [SerializeField] private ParticleSystem pickupEffect;
        [SerializeField] private float lifetime = 20f;
        [Tooltip("撿到時觸發（可以拖 RandomPitchAudio.Play 之類的回饋）")]
        public UnityEvent OnPickedUp;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            if (lifetime > 0f)
                Destroy(gameObject, lifetime);
        }

        // 用 Stay 而不是 Enter：血滿時站在補血上，掉血之後還是撿得起來
        private void OnTriggerStay2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
                return;

            GameObject player = other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject;
            if (!Apply(player))
                return;

            OnPickedUp?.Invoke();
            if (pickupEffect != null)
            {
                ParticleSystem ps = Instantiate(pickupEffect, transform.position, Quaternion.identity);
                var main = ps.main;
                Destroy(ps.gameObject, main.duration + main.startLifetime.constantMax);
            }

            Destroy(gameObject);
        }

        protected abstract bool Apply(GameObject player);
    }
}
