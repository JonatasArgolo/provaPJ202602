using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class ZombieController : MonoBehaviour
{
    public static event Action<ZombieController> OnAnyZombieDied;
    public static int HordeAlive { get; private set; }

    [Header("Tipo")]
    public string zombieName = "Andarilho";
    public bool isHorde;                    // marcado pelo spawner da horda final

    [Header("Atributos")]
    public float speed = 1.2f;
    public float detectionRange = 10f;      // 0 = sempre persegue
    public int contactDamage = 8;
    public float attackRange = 0.9f;
    public float attackCooldown = 1f;
    public int scoreValue = 10;

    [Header("Animação (nomes dos estados no SpriteSet)")]
    public string idleState = "Idle";
    public string moveState = "Walk";       
    public string attackState = "Attack1";
    public string hitState = "TakeDamage";
    public string dieState = "Die";

    [Header("Efeitos (opcional)")]
    public GameObject hitEffectPrefab;      
    public float deathDelay = 2f;

    private Rigidbody2D rb;
    private Health health;
    private DirectionalSpriteAnimator anim;
    private Transform player;
    private Health playerHealth;

    private float nextAttackTime;
    private float stunUntil;
    private bool dead;
    private int lastHp;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        HordeAlive = 0;
        OnAnyZombieDied = null;
    }

    public static void ResetHorde() => HordeAlive = 0;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        anim = GetComponent<DirectionalSpriteAnimator>();
        if (anim == null) anim = GetComponentInChildren<DirectionalSpriteAnimator>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        lastHp = health.maxHealth;
        health.OnHealthChanged += HandleHealthChanged;
        health.OnDied += HandleDied;
    }

    void OnDestroy()
    {
        if (health != null)
        {
            health.OnHealthChanged -= HandleHealthChanged;
            health.OnDied -= HandleDied;
        }
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
        }
        if (isHorde) HordeAlive++;
    }

    void FixedUpdate()
    {
        if (dead) return;

        if (player == null || (playerHealth != null && playerHealth.IsDead))
        {
            Stop();
            SetState(idleState);
            return;
        }

        Vector2 toPlayer = (Vector2)player.position - rb.position;
        float dist = toPlayer.magnitude;

        if (detectionRange > 0f && dist > detectionRange)
        {
            Stop();
            SetState(idleState);
            return;
        }

        if (anim != null) anim.SetFacing(toPlayer);

        if (Time.time < stunUntil)
        {
            Stop();
            return;
        }

        if (dist <= attackRange)
        {
            Stop();
            SetState(idleState);
            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                if (playerHealth != null) playerHealth.TakeDamage(contactDamage);
                if (anim != null) anim.PlayOnce(attackState, 1.5f);
            }
            return;
        }

        Vector2 dir = toPlayer / dist;
        rb.linearVelocity = dir * speed;
        SetState(moveState);
    }

    void HandleHealthChanged(int current, int max)
    {
        if (dead) return;

        if (current < lastHp)
        {
            stunUntil = Time.time + 0.2f;
            if (current > 0 && anim != null) anim.PlayOnce(hitState, 2.5f);
            if (hitEffectPrefab != null)
            {
                GameObject fx = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
                Destroy(fx, 1f);
            }
        }
        lastHp = current;
    }

    void HandleDied(Health h)
    {
        dead = true;
        Stop();
        rb.simulated = false; // some colisão, balas passam
        if (anim != null) anim.PlayHold(dieState);

        if (isHorde) HordeAlive = Mathf.Max(0, HordeAlive - 1);
        if (GameManager.Instance != null) GameManager.Instance.AddScore(scoreValue);
        OnAnyZombieDied?.Invoke(this);

        Destroy(gameObject, deathDelay);
    }

    void Stop()
    {
        rb.linearVelocity = Vector2.zero;
    }

    void SetState(string state)
    {
        if (anim != null) anim.SetState(state);
    }
}