using System.Collections;
using TMPro;
using UnityEngine;

// No objeto "Helicoptero": um CircleCollider2D com Is Trigger (área de embarque, raio ~3)
// Opcional: um objeto FILHO "Bloqueio" com BoxCollider2D (sólido) que impede passar pelo
// helicóptero enquanto a horda estiver viva. Arraste o filho em "Solid Blocker".
[RequireComponent(typeof(Collider2D))]
public class Helicopter : MonoBehaviour
{
    [Tooltip("Opcional: spawners da horda final (a vitória só libera depois que todos nasceram)")]
    public ZombieSpawner[] hordeSpawners;

    [Tooltip("Collider SÓLIDO (em um objeto filho). É desligado quando a horda acaba")]
    public Collider2D solidBlocker;

    [Header("Mensagens (opcional)")]
    public TMP_Text hintText;
    public string lockedMessage = "Elimine toda a horda para liberar o helicóptero!";
    public float messageTime = 2.5f;

    private bool boarded;
    private float nextHintTime;
    private Coroutine hideRoutine;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    public bool IsUnlocked
    {
        get
        {
            if (hordeSpawners != null)
                foreach (ZombieSpawner s in hordeSpawners)
                    if (s != null && !s.HasSpawned) return false;
            return ZombieController.HordeAlive == 0;
        }
    }

    void Update()
    {
        // enquanto houver horda: sólido. Horda eliminada: o player pode entrar.
        if (solidBlocker != null) solidBlocker.enabled = !IsUnlocked;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (boarded || !other.CompareTag("Player")) return;

        if (IsUnlocked)
        {
            boarded = true;
            foreach (SpriteRenderer sr in other.GetComponentsInChildren<SpriteRenderer>())
                sr.enabled = false; // "embarcou"
            if (GameManager.Instance != null) GameManager.Instance.Victory();
        }
        else if (Time.time >= nextHintTime)
        {
            nextHintTime = Time.time + messageTime + 1f;
            ShowHint(lockedMessage);
        }
    }

    void ShowHint(string message)
    {
        if (hintText == null) return;
        hintText.text = message;
        hintText.gameObject.SetActive(true);
        if (hideRoutine != null) StopCoroutine(hideRoutine);
        hideRoutine = StartCoroutine(HideHint());
    }

    IEnumerator HideHint()
    {
        yield return new WaitForSeconds(messageTime);
        hintText.gameObject.SetActive(false);
    }
}