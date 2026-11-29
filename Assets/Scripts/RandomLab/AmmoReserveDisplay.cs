using TMPro;
using UnityEngine;

namespace RandomLab
{
    /// <summary>HUD 上顯示備彈數量。</summary>
    public class AmmoReserveDisplay : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;
        [SerializeField] private AmmoReserve reserve;

        private void Awake()
        {
            if (text == null)
                text = GetComponent<TMP_Text>();
            if (reserve == null)
                reserve = FindFirstObjectByType<AmmoReserve>();
        }

        private void Update()
        {
            if (text == null)
                return;
            if (reserve == null)
            {
                text.text = "";
                return;
            }

            text.text = reserve.Infinite ? "Reserve: ∞" : $"Reserve: {reserve.Amount}/{reserve.MaxAmount}";
            text.color = !reserve.Infinite && reserve.Amount == 0 ? new Color(1f, 0.4f, 0.4f) : Color.white;
        }
    }
}
