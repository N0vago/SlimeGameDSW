using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelection : MonoBehaviour
{
    [Header("Level Button References")]
    [SerializeField] private LevelButton[] levelButtons;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "Main Menu";

    [Header("UI References")]
    [SerializeField] private Button backButton;

    [Header("Optional: Audio")]
    [SerializeField] private AudioSource buttonClickSound;
    [SerializeField] private AudioSource lockedSound;

    private void Start()
    {
        InitializeLevelButtons();
        SetupBackButton();
    }

    private void InitializeLevelButtons()
    {

        if (levelButtons == null || levelButtons.Length == 0)
        {
            levelButtons = levelButtons = GameObject.FindObjectsByType<LevelButton>(FindObjectsSortMode.None);

        }

        foreach (LevelButton button in levelButtons)
        {
            if (button != null)
            {
                button.Initialize(this);
            }
        }

        UpdateLevelButtons();
    }

    private void UpdateLevelButtons()
    {
        foreach (LevelButton button in levelButtons)
        {
            if (button != null)
            {
                int levelNumber = button.GetLevelNumber();
                bool isUnlocked = GameManager.Instance.IsLevelUnlocked(levelNumber);
                bool isCompleted = GameManager.Instance.IsLevelCompleted(levelNumber);

                button.SetLockState(!isUnlocked);
                button.SetCompletedState(isCompleted);
            }
        }
    }

    public void OnLevelButtonClicked(int levelNumber)
    {
        if (!GameManager.Instance.IsLevelUnlocked(levelNumber))
        {
            Debug.Log("Level " + levelNumber + " is locked!");
            
            if (lockedSound != null)
            {
                lockedSound.Play();
            }
            
            return;
        }

        Debug.Log("Loading Level " + levelNumber + "...");
        
        if (buttonClickSound != null)
        {
            buttonClickSound.Play();
        }
        PlayerPrefs.SetInt("SelectedLevel", levelNumber);
        PlayerPrefs.Save();
        
        SceneManager.LoadScene(levelNumber);
    }
    

    public void OnBackButtonClicked()
    {
        Debug.Log("Returning to Main Menu...");
        
        if (buttonClickSound != null)
        {
            buttonClickSound.Play();
        }
        
        if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
        else
        {
            Debug.LogError("Main Menu scene name is not set!");
        }
    }

    private void SetupBackButton()
    {
        if (backButton != null)
        {
            backButton.onClick.AddListener(OnBackButtonClicked);
        }
    }

    private void OnDestroy()
    {
        if (backButton != null)
        {
            backButton.onClick.RemoveListener(OnBackButtonClicked);
        }
    }
    
    public void BackToMainMenu()
    {
        OnBackButtonClicked();
    }
    
    [ContextMenu("Unlock All Levels")]
    public void UnlockAllLevels()
    {
        for (int i = 1; i <= GameManager.Instance.GetTotalLevels(); i++)
        {
            GameManager.Instance.UnlockLevel(i);
        }
        UpdateLevelButtons();
    }
    
    [ContextMenu("Reset All Progress")]
    public void ResetProgress()
    {
        GameManager.Instance.ResetAllProgress();
        UpdateLevelButtons();
    }
}