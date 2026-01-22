using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Coin : MonoBehaviour
{
    [Header("Collection")]
    [Tooltip("Tag used to identify the player object")]
    [SerializeField] private string playerTag = "Player";
    [Tooltip("Animator boolean name on the slime to play swallow animation (must be a bool parameter)")]
    [SerializeField] private string swallowTrigger = "Swallow";
    [Tooltip("Seconds to animate the coin shrinking before it is removed")]
    [SerializeField] private float swallowDuration = 0.45f;
    [Tooltip("Amount added to the collected coins counter when picked up (always forced to 1)")]
    [SerializeField] private int coinValue = 1;

    [Header("Optional Audio")]
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private float collectVolume = 1f;

    [Header("UI (optional)")]
    [Tooltip("Direct reference to a UnityEngine.UI.Text that shows the collected coins. Assign one of these instead of using the scene name lookup.")]
    [SerializeField] private Text coinsUIText;
    [Tooltip("Direct reference to a TextMeshProUGUI that shows the collected coins. Assign one of these instead of using the scene name lookup.")]
    [SerializeField] private TextMeshProUGUI coinsTMPText;
    
    private bool isCollected = false;

    private AudioSource audioSource;
    private Collider2D col2d;
    private Vector3 originalScale;

    private const string COINS_PREFS_KEY = "CoinsCollected";
    private const string DEFAULT_UI_NAME = "Coins Collected";

    private Animator collectedAnimatorRef;
    private PlayerController collectedPlayerController;

    private void OnValidate()
    {
        if (coinValue != 1)
        {
            coinValue = 1;
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }
    }

    private void Awake()
    {
        coinValue = 1;

        col2d = GetComponent<Collider2D>();
        originalScale = transform.localScale;
        
        if (col2d == null)
            Debug.LogWarning($"{name}: No Collider2D found. Coin will not detect player.");
        
        if (collectSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.clip = collectSound;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;
        if (other == null) return;

        if (!other.CompareTag(playerTag))
            return;

        isCollected = true;
        
        Animator slimeAnimator = other.GetComponentInChildren<Animator>();
        collectedAnimatorRef = slimeAnimator;
        
        collectedPlayerController = other.GetComponent<PlayerController>();

        if (collectedPlayerController != null)
        {
            collectedPlayerController.SetInputEnabled(false);
        }

        if (slimeAnimator != null && !string.IsNullOrEmpty(swallowTrigger))
        {
            try
            {
                slimeAnimator.SetBool(swallowTrigger, true);
            }
            catch
            {
                // ignore
            }
        }


        if (col2d != null) col2d.enabled = false;


        if (audioSource != null)
        {
            audioSource.volume = collectVolume;
            audioSource.Play();
        }

        StartCoroutine(SwallowAndDestroy());
    }

    private IEnumerator SwallowAndDestroy()
    {
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = Vector3.zero;
        
        while (elapsed < swallowDuration)
        {
            float t = Mathf.Clamp01(elapsed / swallowDuration);
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        transform.localScale = targetScale;
        
        if (collectedAnimatorRef != null && !string.IsNullOrEmpty(swallowTrigger))
        {
            try
            {
                collectedAnimatorRef.SetBool(swallowTrigger, false);
            }
            catch
            {
                // ignore
            }
        }
        
        if (collectedPlayerController != null)
        {
            collectedPlayerController.SetInputEnabled(true);
        }
        
        int current = PlayerPrefs.GetInt(COINS_PREFS_KEY, 0);
        current += coinValue;
        PlayerPrefs.SetInt(COINS_PREFS_KEY, current);
        PlayerPrefs.Save();
        
        UpdateCoinsUI(current);
        
        Destroy(gameObject);
    }

    private void UpdateCoinsUI(int value)
    {
        if (coinsUIText != null)
        {
            coinsUIText.text = value.ToString();
            return;
        }

        if (coinsTMPText != null)
        {
            coinsTMPText.text = value.ToString();
            return;
        }
        
        var allTexts = Object.FindObjectsByType<Text>(FindObjectsSortMode.None);
        foreach (var t in allTexts)
        {
            if (t.gameObject.name != DEFAULT_UI_NAME) continue;
            if (t.gameObject.GetComponentInParent<Coin>() != null) continue;
            t.text = value.ToString();
            return;
        }
        
        var allTmps = Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None);
        foreach (var tm in allTmps)
        {
            if (tm.gameObject.name != DEFAULT_UI_NAME) continue;
            if (tm.gameObject.GetComponentInParent<Coin>() != null) continue;
            tm.text = value.ToString();
            return;
        }
    }
}