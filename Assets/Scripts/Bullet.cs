using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public int damage = 25;
    public float lifetime = 1f;

    [Header("Partículas (opcional)")]
    public GameObject muzzleFlashPrefab;   // clarão ao disparar (sprites de GunFire)
    public GameObject hitEffectPrefab;     // sangue ao acertar um zumbi (sprites de Blood)
    public float flashAngleOffset = 0f;    // ajuste se o clarão aparecer girado errado
    public Vector2 flashOffset = Vector2.zero; // desloca o clarão (ex.: Y negativo desce o clarão até a ponta da arma)
    public float flashForward = 0f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector2 direction)
    {
        rb.linearVelocity = direction.normalized * speed;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        if (muzzleFlashPrefab != null) SpawnMuzzleFlash(direction, angle);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) return;
        if (other.isTrigger) return; // ignora zonas (telhado, pickups etc.)

        Health h = other.GetComponentInParent<Health>();
        if (h != null)
        {
            h.TakeDamage(damage);
            if (hitEffectPrefab != null) SpawnEffect(hitEffectPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    // Se o clarão tiver DirectionalSpriteAnimator, ele escolhe a linha (direção) do sprite sheet.
    // Se não tiver, o objeto é apenas girado para o lado da mira (use Flash Angle Offset para corrigir).
    void SpawnMuzzleFlash(Vector2 direction, float angle)
    {
        GameObject fx = Instantiate(muzzleFlashPrefab, transform.position, Quaternion.Euler(0f, 0f, angle + flashAngleOffset));

        DirectionalSpriteAnimator dirAnim = fx.GetComponent<DirectionalSpriteAnimator>();
        if (dirAnim != null)
        {
            fx.transform.rotation = Quaternion.identity;
            dirAnim.SetFacing(direction);
        }

        Destroy(fx, 1.5f);
    }

    static void SpawnEffect(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        GameObject fx = Instantiate(prefab, position, rotation);
        Destroy(fx, 1.5f);
    }
}