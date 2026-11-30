using UnityEngine;

public enum PickupType { Ammo, Health }

// Crie 2 prefabs: "AmmoPack" (type = Ammo) e "MedKit" (type = Health)
[RequireComponent(typeof(Collider2D))]
public class Pickup : MonoBehaviour
{
    public PickupType type = PickupType.Ammo;
    public int amount = 20;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (type == PickupType.Ammo)
        {
            PlayerShooting shooting = other.GetComponentInParent<PlayerShooting>();
            if (shooting == null || !shooting.CanReceiveAmmo) return; // reserva cheia: não consome
            shooting.AddAmmo(amount);
        }
        else
        {
            Health health = other.GetComponentInParent<Health>();
            if (health == null || health.CurrentHealth >= health.maxHealth) return;   // vida cheia: não consome
            health.Heal(amount);
        }

        Destroy(gameObject);
    }
}