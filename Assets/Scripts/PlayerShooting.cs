using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerShooting : MonoBehaviour
{
    public Bullet bulletPrefab;
    public Transform firePoint;      // ponta do rifle (filho vazio do Player)
    public float fireRate = 0.25f;

    [Header("Munição e recarga")]
    public int magazineSize = 30;    // balas no pente
    public int startReserve = 30;    // balas guardadas no começo
    public int maxReserve = 90;      // máximo de balas guardadas
    public float reloadTime = 1.2f;
    public KeyCode reloadKey = KeyCode.R;

    [Header("Efeitos e animação (opcional)")]
    public GameObject muzzleFlashPrefab;       // (o clarão agora fica no prefab da Bullet; mantido por compatibilidade)
    public float muzzleFlashLifetime = 0.2f;
    public string shootState = "Attack1";      // estado do SpriteSet do Player
    public float shootAnimSpeed = 3f;

    public int MagazineAmmo { get; private set; }
    public int ReserveAmmo { get; private set; }
    public bool IsReloading { get; private set; }

    // Compatibilidade com scripts antigos (Pickup / HUD)
    public int CurrentAmmo => MagazineAmmo + ReserveAmmo;
    public int maxAmmo => magazineSize + maxReserve;
    public bool CanReceiveAmmo => ReserveAmmo < maxReserve;

    public event Action<int> OnAmmoChanged;

    private PlayerController player;
    private float nextFireTime;

    void Start()
    {
        player = GetComponent<PlayerController>();
        MagazineAmmo = magazineSize;
        ReserveAmmo = Mathf.Min(startReserve, maxReserve);
        Notify();
    }

    void Update()
    {
        if (!player.canMove || IsReloading) return;

        if (Input.GetKeyDown(reloadKey))
        {
            StartReload();
            return;
        }

        if (Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space)) TryShoot();
    }

    void TryShoot()
    {
        if (Time.time < nextFireTime) return;

        if (MagazineAmmo <= 0)
        {
            StartReload(); // pente vazio: recarrega sozinho
            return;
        }

        if (bulletPrefab == null)
        {
            Debug.LogWarning("PlayerShooting: falta arrastar o prefab da Bullet em 'Bullet Prefab'.");
            return;
        }

        nextFireTime = Time.time + fireRate;
        MagazineAmmo--;
        Notify();

        Vector3 pos = firePoint != null ? firePoint.position : transform.position;
        Vector2 dir = player.AimDirection;

        Bullet b = Instantiate(bulletPrefab, pos, Quaternion.identity);
        b.Launch(dir);

        player.PlayShootAnimation(shootState, shootAnimSpeed);

        if (MagazineAmmo == 0) StartReload(); // acabou o pente: recarrega automaticamente
    }

    public void StartReload()
    {
        if (IsReloading || MagazineAmmo >= magazineSize || ReserveAmmo <= 0) return;
        StartCoroutine(ReloadRoutine());
    }

    IEnumerator ReloadRoutine()
    {
        IsReloading = true;
        Notify();
        yield return new WaitForSeconds(reloadTime);

        int needed = magazineSize - MagazineAmmo;
        int taken = Mathf.Min(needed, ReserveAmmo);
        MagazineAmmo += taken;
        ReserveAmmo -= taken;

        IsReloading = false;
        Notify();
    }

    // Chamado pelo Pickup: soma na reserva
    public void AddAmmo(int amount)
    {
        ReserveAmmo = Mathf.Min(maxReserve, ReserveAmmo + amount);
        Notify();
        if (MagazineAmmo == 0 && !IsReloading) StartReload();
    }

    void Notify()
    {
        OnAmmoChanged?.Invoke(MagazineAmmo);
    }
}