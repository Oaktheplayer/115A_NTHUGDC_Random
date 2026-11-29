using TMPro;
using UnityEngine;

namespace RandomLab
{
    /// <summary>飄起來再淡出的傷害數字（世界座標的 TextMeshPro）。</summary>
    public class DamagePopup : MonoBehaviour
    {
        [SerializeField] private TextMeshPro text;
        [SerializeField] private float lifetime = 0.7f;
        [SerializeField] private float riseSpeed = 1.5f;

        private float age;
        private Color color;

        public void Show(string value, bool crit)
        {
            if (text == null)
                text = GetComponent<TextMeshPro>();
            text.text = value;
            color = crit ? new Color(1f, 0.85f, 0.1f) : Color.white;
            text.color = color;
            transform.localScale = Vector3.one * (crit ? 1.6f : 1f);
        }

        private void Update()
        {
            age += Time.deltaTime;
            transform.position += Vector3.up * (riseSpeed * Time.deltaTime);
            if (text != null)
            {
                color.a = 1f - age / lifetime;
                text.color = color;
            }
            if (age >= lifetime)
                Destroy(gameObject);
        }
    }
}
