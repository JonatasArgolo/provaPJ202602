using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    public string gameSceneName = "MainScene";
    public TMP_Text selectedText;               // opcional: "Capitã Silva selecionada"
    public GameObject[] selectionHighlights;    // opcional: 0 = Capitão, 1 = Capitã

    void Start()
    {
        Time.timeScale = 1f;
        SelectCharacter(GameSettings.SelectedCharacter);
    }

    
    public void SelectCharacter(int index)
    {
        GameSettings.SelectedCharacter = index;

        if (selectionHighlights != null)
            for (int i = 0; i < selectionHighlights.Length; i++)
                if (selectionHighlights[i] != null) selectionHighlights[i].SetActive(i == index);

        if (selectedText != null)
            selectedText.text = index == 0 ? "Capitão Silva" : "Capitã Silva";
    }

   
    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}