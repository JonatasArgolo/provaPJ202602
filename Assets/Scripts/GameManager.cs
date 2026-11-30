using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Player")]
    public PlayerController player;

    [Header("Personagem escolhido (0 = Capitão, 1 = Capitã)")]
    public SpriteSet[] characterSpriteSets = new SpriteSet[2];   // animações (SpriteSet_Sobrevivente...)
    public Sprite[] characterSprites = new Sprite[2];            // reserva: sprite parado
    public Sprite[] characterPortraits = new Sprite[2];
    public Image portraitImage;

    [Header("Pontuação")]
    public TMP_Text scoreText;
    public int victoryBonus = 200;
    public int Score { get; private set; }

    [Header("Tela final (GameOverScreen)")]
    public GameObject endScreen;
    public TMP_Text endTitleText;
    public TMP_Text endScoreText;            
    public float defeatDelay = 1.5f;
    public string menuSceneName = "StartScene";

    public bool GameEnded { get; private set; }

    private Health playerHealth;
    private bool endShown;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        ZombieController.ResetHorde();
    }

    void Start()
    {
        ApplyCharacter();
        UpdateScoreUI();
        if (endScreen != null) endScreen.SetActive(false);

        if (player != null)
        {
            playerHealth = player.GetComponent<Health>();
            if (playerHealth != null) playerHealth.OnDied += OnPlayerDied;
            else Debug.LogWarning("GameManager: o Player precisa do componente Health.");
        }
    }

    void OnDestroy()
    {
        if (playerHealth != null) playerHealth.OnDied -= OnPlayerDied;
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        if (endShown && Input.GetKeyDown(KeyCode.R)) RestartGame();
    }

    void ApplyCharacter()
    {
        int idx = Mathf.Clamp(GameSettings.SelectedCharacter, 0, 1);

        if (player != null)
        {
            DirectionalSpriteAnimator anim = player.GetComponent<DirectionalSpriteAnimator>();
            SpriteRenderer sr = player.GetComponent<SpriteRenderer>();

            if (anim != null && idx < characterSpriteSets.Length && characterSpriteSets[idx] != null)
                anim.SetSpriteSet(characterSpriteSets[idx]);
            else if (sr != null && idx < characterSprites.Length && characterSprites[idx] != null)
                sr.sprite = characterSprites[idx];
        }

        if (portraitImage != null && idx < characterPortraits.Length && characterPortraits[idx] != null)
            portraitImage.sprite = characterPortraits[idx];
    }

    public void AddScore(int points)
    {
        if (GameEnded) return;
        Score += points;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "Pontos: " + Score;
    }

    void OnPlayerDied(Health h) => Defeat();

   
    public void Victory() => EndGame(true, 0f);
    public void Defeat() => EndGame(false, defeatDelay);

    void EndGame(bool victory, float delay)
    {
        if (GameEnded) return;
        GameEnded = true;

        if (victory) Score += victoryBonus;
        UpdateScoreUI();
        if (player != null) player.canMove = false;

        StartCoroutine(ShowEndScreen(victory, delay));
    }

    IEnumerator ShowEndScreen(bool victory, float delay)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);

        if (endScreen != null) endScreen.SetActive(true);

        string result = victory ? "VITÓRIA!" : "DERROTA";
        string scoreMsg = "Pontuação final: " + Score;

        if (endTitleText != null) endTitleText.text = result;
        if (endScoreText != null) endScoreText.text = scoreMsg;
        else if (endTitleText != null) endTitleText.text += "\n" + scoreMsg;

        endShown = true;
        Time.timeScale = 0f;
    }

  
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}