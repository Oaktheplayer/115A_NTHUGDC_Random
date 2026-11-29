using Combat;
using UnityEngine;

namespace RandomLab
{
    public class HealthPickup : ContactPickup
    {
        [SerializeField, Min(1)] private int amount = 1;

        protected override bool Apply(GameObject player)
        {
            var health = player.GetComponentInParent<Health>();
            if (health == null || health.Value >= health.MaxValue)
                return false;

            health.TakeHeal(amount);
            return true;
        }
    }
}
