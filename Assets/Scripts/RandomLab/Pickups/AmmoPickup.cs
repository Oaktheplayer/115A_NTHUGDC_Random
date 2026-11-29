using UnityEngine;

namespace RandomLab
{
    /// <summary>補備彈。手槍 1 發 1 傷、敵人 3～5 血，平均一隻要 3 發左右；7 發 × 40% 掉率 ≈ 2.8 發／隻，大約打平。</summary>
    public class AmmoPickup : ContactPickup
    {
        [SerializeField, Min(1)] private int amount = 7;

        protected override bool Apply(GameObject player)
        {
            var reserve = player.GetComponentInParent<AmmoReserve>();
            return reserve != null && reserve.Add(amount) > 0;
        }
    }
}
