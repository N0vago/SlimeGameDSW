using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Button References")]
    [SerializeField] private Button startGameButton;

    [Header("Scene Settings")]
    [SerializeField] private string levelSelectionSceneName = "Level Selection";
    [SerializeField] private float transitionDelay = 0.3f;

    [Header("Optional: Audio")]
    [SerializeField] private AudioSource buttonClickSound;

    private void Start()
    {
        if (startGameButton != null)
        {
            startGameButton.onClick.AddListener(OnStartGameClicked);
        }
        else
        {
            Debug.LogWarning("Start Game Button is not assigned in the Inspector!");
        }
    }

    private void OnDestroy()
    {
        if (startGameButton != null)
        {
            startGameButton.onClick.RemoveListener(OnStartGameClicked);
        }
    }

    public void OnStartGameClicked()
    {
        Debug.Log("Start Game button clicked! Loading Level Selection scene...");

        if (buttonClickSound != null)
        {
            buttonClickSound.Play();
        }

        if (startGameButton != null)
        {
            startGameButton.interactable = false;
        }

        StartCoroutine(LoadSceneWithDelay(levelSelectionSceneName, transitionDelay));
    }
    
    private System.Collections.IEnumerator LoadSceneWithDelay(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("Scene name is empty! Cannot load scene.");
            
            if (startGameButton != null)
            {
                startGameButton.interactable = true;
            }
        }
    }
}