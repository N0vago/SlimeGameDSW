using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameLaunch : MonoBehaviour
{
    [Header("Slime References")]
    [SerializeField] private Transform slimeTransform;
    [SerializeField] private Animator slimeAnimator;

    [Header("Movement Settings")]
    [SerializeField] private Vector3 startPosition;
    [SerializeField] private Vector3 jumpStartPosition;

#pragma warning disable CS0414
    [SerializeField] private float moveSpeed = 3f;
#pragma warning restore CS0414

    [SerializeField] private float movementDuration = 2f;

    [Header("Jump Settings")]
    [SerializeField] private Vector3 spikePosition;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float jumpDuration = 1f;

    [Header("Death Settings")]
    [SerializeField] private float deathDelay = 1.5f;

    [Header("Scene Transition")]
    [SerializeField] private string nextSceneName = "MainMenu";
    [SerializeField] private float sceneTransitionDelay = 2f;

    [Header("Animation Parameters")]
    [SerializeField] private string moveAnimationTrigger = "Move";
    [SerializeField] private string jumpAnimationTrigger = "Jump";
    [SerializeField] private string dieAnimationTrigger = "Die";

    [Header("Gizmo Settings")]
    [SerializeField] private Color startPositionColor = Color.green;
    [SerializeField] private Color jumpStartPositionColor = Color.yellow;
    [SerializeField] private Color spikePositionColor = Color.red;
    [SerializeField] private float gizmoSphereRadius = 0.3f;

    private enum SlimeState
    {
        Moving,
        Jumping,
        Dying,
        Complete
    }

#pragma warning disable CS0414
    private SlimeState currentState = SlimeState.Moving;
#pragma warning restore CS0414

    void Start()
    {
        if (slimeTransform != null)
        {
            slimeTransform.position = startPosition;
        }
        
        StartCoroutine(GameLaunchSequence());
    }

    private IEnumerator GameLaunchSequence()
    {
        yield return new WaitForSeconds(0.5f);
        
        yield return StartCoroutine(MoveSlime());

        yield return StartCoroutine(JumpToSpike());

        yield return StartCoroutine(DieOnSpike());
        
        yield return new WaitForSeconds(sceneTransitionDelay);
        LoadNextScene();
    }

    private IEnumerator MoveSlime()
    {
        currentState = SlimeState.Moving;
        
        if (slimeAnimator != null)
        {
            slimeAnimator.SetTrigger(moveAnimationTrigger);
        }

        float elapsedTime = 0f;

        while (elapsedTime < movementDuration)
        {
            if (slimeTransform != null)
            {
                slimeTransform.position = Vector3.Lerp(startPosition, jumpStartPosition, elapsedTime / movementDuration);
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        if (slimeTransform != null)
        {
            slimeTransform.position = jumpStartPosition;
        }
    }

    private IEnumerator JumpToSpike()
    {
        currentState = SlimeState.Jumping;
        
        if (slimeAnimator != null)
        {
            slimeAnimator.SetTrigger(jumpAnimationTrigger);
        }

        float elapsedTime = 0f;
        Vector3 startPos = jumpStartPosition;

        while (elapsedTime < jumpDuration)
        {
            float t = elapsedTime / jumpDuration;
            
            Vector3 currentPos = Vector3.Lerp(startPos, spikePosition, t);
            
            float heightOffset = jumpHeight * Mathf.Sin(Mathf.PI * t);
            currentPos.y += heightOffset;

            if (slimeTransform != null)
            {
                slimeTransform.position = currentPos;
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        if (slimeTransform != null)
        {
            slimeTransform.position = spikePosition;
        }
    }

    private IEnumerator DieOnSpike()
    {
        currentState = SlimeState.Dying;
        
        yield return new WaitForSeconds(deathDelay);
        
        if (slimeAnimator != null)
        {
            slimeAnimator.SetTrigger(dieAnimationTrigger);
        }

        currentState = SlimeState.Complete;
    }

    private void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("Next scene name is not set!");
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = startPositionColor;
        Gizmos.DrawSphere(startPosition, gizmoSphereRadius);
        Gizmos.DrawWireSphere(startPosition, gizmoSphereRadius * 1.5f);
        
        Gizmos.color = jumpStartPositionColor;
        Gizmos.DrawSphere(jumpStartPosition, gizmoSphereRadius);
        Gizmos.DrawWireSphere(jumpStartPosition, gizmoSphereRadius * 1.5f);
        
        Gizmos.color = spikePositionColor;
        Gizmos.DrawSphere(spikePosition, gizmoSphereRadius);
        Gizmos.DrawWireSphere(spikePosition, gizmoSphereRadius * 1.5f);
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(startPosition, jumpStartPosition);
        
        Gizmos.color = Color.magenta;
        Vector3 previousPoint = jumpStartPosition;
        int arcSegments = 20;

        for (int i = 1; i <= arcSegments; i++)
        {
            float t = i / (float)arcSegments;
            Vector3 point = Vector3.Lerp(jumpStartPosition, spikePosition, t);
            point.y += jumpHeight * Mathf.Sin(Mathf.PI * t);

            Gizmos.DrawLine(previousPoint, point);
            previousPoint = point;
        }
        
#if UNITY_EDITOR
        UnityEditor.Handles.Label(startPosition + Vector3.up * 0.5f, "Start");
        UnityEditor.Handles.Label(jumpStartPosition + Vector3.up * 0.5f, "Jump Start");
        UnityEditor.Handles.Label(spikePosition + Vector3.up * 0.5f, "Spike (Death)");
#endif
    }
}
