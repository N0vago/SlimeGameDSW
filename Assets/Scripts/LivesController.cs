using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class LivesController : MonoBehaviour
{
    [Header("Lives UI")]
    [Tooltip("UI Images for hearts in order (left => right). They will be disabled as lives are lost.")]
    [SerializeField] private Image[] heartImages;

    [Tooltip("Alternative: drag the heart GameObjects (each must have an Image). Used when heartImages is not assigned.")]
    [SerializeField] private GameObject[] heartObjects;

    [Tooltip("Name of scene to load when lives reach zero. Leave empty to just log Game Over.")]
    [SerializeField] private string gameOverSceneName = "Level Selection";

    [Tooltip("Optional delay before showing Game Over scene (seconds).")]
    [SerializeField] private float gameOverDelay = 1f;

    [Tooltip("Animator trigger name to play on player when they die.")]
    [SerializeField] private string dieAnimatorTrigger = "Die";

    [Header("Game Over Panel (optional)")]
    [Tooltip("If assigned, this panel will be shown when lives reach zero instead of loading the Game Over scene.")]
    [SerializeField] private GameObject gameOverPanel;
    [Tooltip("Retry button inside the gameOverPanel. If assigned, will reload the current scene when pressed.")]
    [SerializeField] private Button retryButton;

    private int maxLives;
    private int currentLives;

    private HashSet<GameObject> processing = new HashSet<GameObject>();

    private void Awake()
    {
        if (heartImages == null || heartImages.Length == 0)
        {
            if (heartObjects != null && heartObjects.Length > 0)
            {
                heartImages = heartObjects.Select(go =>
                {
                    if (go == null) return null;
                    var img = go.GetComponent<Image>();
                    if (img == null)
                        Debug.LogWarning($"LivesController: heart GameObject '{go.name}' has no Image component.");
                    return img;
                }).Where(i => i != null).ToArray();
            }
            else
            {
                heartImages = GetComponentsInChildren<Image>(true)
                    .Where(i => i.gameObject != this.gameObject)
                    .ToArray();
            }
        }

        maxLives = Mathf.Max(heartImages != null ? heartImages.Length : 0, 0);
        currentLives = maxLives;
        RefreshHearts();

        if (retryButton != null)
            retryButton.onClick.AddListener(OnRetryPressed);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (retryButton != null)
            retryButton.onClick.RemoveListener(OnRetryPressed);
    }
    
    public void HandlePlayerDeath(GameObject player)
    {
        if (player == null) return;
        if (processing.Contains(player)) return;

        processing.Add(player);

        if (currentLives <= 0)
        {
            processing.Remove(player);
            return;
        }

        currentLives = Mathf.Max(0, currentLives - 1);
        RefreshHearts();

        var animator = player.GetComponentInChildren<Animator>();
        if (animator != null && !string.IsNullOrEmpty(dieAnimatorTrigger))
        {
            try { animator.SetTrigger(dieAnimatorTrigger); } catch { }
        }

        var pc = player.GetComponent<PlayerController>();
        if (pc != null)
        {
            pc.SetInputEnabled(false);
        }

        if (currentLives > 0)
        {
            if (RespawnManager.Instance != null)
            {
                RespawnManager.Instance.Respawn(player);
                StartCoroutine(ReleaseLockAfterDelay(player, RespawnManager.Instance.RespawnDelay + 0.2f));
            }
            else
            {
                if (pc != null) pc.SetInputEnabled(true);
                processing.Remove(player);
            }
        }
        else
        {
            StartCoroutine(HandleGameOver(player));
        }
    }

    private IEnumerator ReleaseLockAfterDelay(GameObject player, float delay)
    {
        yield return new WaitForSeconds(delay);
        processing.Remove(player);

        var pc = player.GetComponent<PlayerController>();
        if (pc != null && pc.enabled)
        {
            pc.SetInputEnabled(true);

            pc.ResetAnimatorToIdle();
        }
    }

    private IEnumerator HandleGameOver(GameObject player)
    {
        Debug.Log("Game Over - no lives remaining.");

        if (player != null)
        {
            var pc = player.GetComponent<PlayerController>();
            if (pc != null) pc.SetInputEnabled(false);
        }
        
        yield return new WaitForSeconds(gameOverDelay);
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            if (!string.IsNullOrEmpty(gameOverSceneName))
                SceneManager.LoadScene(gameOverSceneName);
        }
        
        if (player != null) processing.Remove(player);
    }

    private void RefreshHearts()
    {
        if (heartImages == null) return;
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] == null) continue;
            heartImages[i].enabled = i < currentLives;
        }
    }

    private void OnRetryPressed()
    {
        Time.timeScale = 1f;
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        
        ResetLives();
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ResetLives()
    {
        currentLives = maxLives;
        RefreshHearts();
    }
}