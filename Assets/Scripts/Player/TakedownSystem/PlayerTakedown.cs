using System.Collections;   
using UnityEngine;
using StarterAssets;
using Unity.VisualScripting;

public class PlayerTakedown : MonoBehaviour
{
    [Header("Quest")]
    public string takedownObjectiveId = "perform_takedown";

    [Header("Movement Audio SFX")]
    [Tooltip("Slot AudioSource untuk memutar suara aksi takedown.")]
    public AudioSource audioSource;

    [Tooltip("Suara SFX saat gerakan takedown dimulai (misal: gerak cepat/dash/whoosh).")]
    public AudioClip takedownStartAudioClip;

    [Tooltip("Suara SFX saat sergapan takedown kena musuh.")]
    public AudioClip takedownImpactAudioClip;

    [Range(0f, 1f)] public float audioVolume = 1f;

    private EnemyAI currentTarget;

    private ThirdPersonController controller;
    private CharacterController characterController;
    private Animator playerAnimator;
    private void Start()
    {
        controller = GetComponent<ThirdPersonController>();
        characterController = GetComponent<CharacterController>();
        playerAnimator = GetComponent<Animator>();
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Update()
    {
        if (controller.IsInFinisher)
        {
            return;
        }

        FindTarget();

        if (currentTarget == null)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            StartTakedown();
        }
    }
    private bool _isTakingDown = false;
    private bool _hadDisableMovementBeforeTakedown = false;
    private Coroutine _takedownWatchdogRoutine;
    private float _savedTopLayerWeight = 1f;
    private float _savedCarryLayerWeight = 1f;
    private bool _hasSavedLayerWeights = false;

    private void StartTakedown()
    {
        if (_isTakingDown || currentTarget == null) return;

        currentTarget.ShowTakedownUI(false);

        if (_takedownWatchdogRoutine != null)
        {
            StopCoroutine(_takedownWatchdogRoutine);
            _takedownWatchdogRoutine = null;
        }

        _isTakingDown = true;

        // Pastikan V2 locomotion (RunToStop, IdleTurn, Turn180, RandomIdle) berhenti bersih sebelum Takedown
        var weightAnim = GetComponent<StarterAssets.Prototype.WeightAnimationScript>();
        if (weightAnim != null)
        {
            weightAnim.ResetForExternalAction();
        }

        // Sembunyikan UI persis seperti dialog
        if (DialogueManager.Instance != null && DialogueManager.Instance.uiElementsToHide != null)
        {
            foreach (var uiObj in DialogueManager.Instance.uiElementsToHide)
            {
                if (uiObj != null) uiObj.SetActive(false);
            }
        }

        if (controller != null)
        {
            _hadDisableMovementBeforeTakedown = controller.DisableMovement;
            controller.IsInFinisher = true;
            controller.DisableMovement = true;
            controller.ResetLocomotionState();
        }

        if (characterController != null) characterController.enabled = false;

        if (currentTarget.TakedownPoint != null)
        {
            transform.position = currentTarget.TakedownPoint.position;
            transform.rotation = currentTarget.TakedownPoint.rotation;
        }

        if (characterController != null) characterController.enabled = true;

        if (currentTarget.TakedownCamera != null)
        {
            currentTarget.TakedownCamera.gameObject.SetActive(true);
        }

        if (playerAnimator != null)
        {
            int topLayerIndex = playerAnimator.GetLayerIndex("Top Layer");
            int carryLayerIndex = playerAnimator.GetLayerIndex("CarryLayer");
            if (topLayerIndex >= 0) _savedTopLayerWeight = playerAnimator.GetLayerWeight(topLayerIndex);
            if (carryLayerIndex >= 0) _savedCarryLayerWeight = playerAnimator.GetLayerWeight(carryLayerIndex);
            _hasSavedLayerWeights = true;
            if (topLayerIndex >= 0) playerAnimator.SetLayerWeight(topLayerIndex, 0f);
            if (carryLayerIndex >= 0) playerAnimator.SetLayerWeight(carryLayerIndex, 0f);

            playerAnimator.ResetTrigger("Takedown");
            playerAnimator.CrossFadeInFixedTime("Player_Takedown", 0.1f, 0, 0f);
        }

        if (LayeredSfxPlayer.Instance != null)
        {
            LayeredSfxPlayer.Instance.PlayCombinedClip(takedownStartAudioClip, "TakedownStart", transform.position, audioVolume, 0.96f, 1.05f, 0.15f);
        }

        currentTarget.OnTakedownStart();
        _takedownWatchdogRoutine = StartCoroutine(TakedownWatchdogRoutine());
    }

    private void OnDisable()
    {
        if (_isTakingDown)
        {
            RestoreTakedownLocks();
        }
    }

    private void FindTarget()
    {
        EnemyAI previousTarget = currentTarget;

        currentTarget = null;

        EnemyAI[] enemies =
            FindObjectsByType<EnemyAI>(
                FindObjectsSortMode.None
            );

        float closestDistance = Mathf.Infinity;

        foreach (EnemyAI enemy in enemies)
        {
            enemy.ShowTakedownUI(false);

            if (!enemy.IsPlayerInTakedownArea)
            {
                continue;
            }

            float distance =
                Vector3.Distance(
                    transform.position,
                    enemy.transform.position
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentTarget = enemy;
            }
        }

        if (currentTarget != null)
        {
            currentTarget.ShowTakedownUI(true);
        }
    }
    public void OnTakedownFinished()
    {
        if (!_isTakingDown) return;
        //StartCoroutine(FinishTakedownRoutine());
        TakedownTest();
    }

    private IEnumerator TakedownWatchdogRoutine()
    {
        if (playerAnimator != null)
        {
            float waitEnter = 0f;
            while (_isTakingDown && waitEnter < 0.75f)
            {
                AnimatorStateInfo curr = playerAnimator.GetCurrentAnimatorStateInfo(0);
                if (curr.IsName("Player_Takedown") && !playerAnimator.IsInTransition(0))
                {
                    break;
                }
                waitEnter += Time.deltaTime;
                yield return null;
            }

            float waitFinish = 0f;
            while (_isTakingDown && waitFinish < 20f)
            {
                AnimatorStateInfo curr = playerAnimator.GetCurrentAnimatorStateInfo(0);
                AnimatorStateInfo next = playerAnimator.GetNextAnimatorStateInfo(0);
                bool stillPlaying = curr.IsName("Player_Takedown") || next.IsName("Player_Takedown");
                if (!stillPlaying || (curr.IsName("Player_Takedown") && curr.normalizedTime >= 0.995f))
                {
                    break;
                }
                waitFinish += Time.deltaTime;
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSecondsRealtime(2f);
        }

        // Beri 1 frame kesempatan untuk Animation Event FinishTakedown menembak lebih dulu
        yield return null;

        if (_isTakingDown)
        {
            Debug.LogWarning("[PlayerTakedown] Watchdog fallback menyelesaikan takedown karena Animation Event tidak terpanggil tepat waktu.");
            TakedownTest();
        }
    }

    private void RestoreTakedownLocks()
    {
        _isTakingDown = false;

        if (_takedownWatchdogRoutine != null)
        {
            StopCoroutine(_takedownWatchdogRoutine);
            _takedownWatchdogRoutine = null;
        }

        if (_hasSavedLayerWeights && playerAnimator != null)
        {
            int topLayerIndex = playerAnimator.GetLayerIndex("Top Layer");
            int carryLayerIndex = playerAnimator.GetLayerIndex("CarryLayer");
            if (topLayerIndex >= 0) playerAnimator.SetLayerWeight(topLayerIndex, _savedTopLayerWeight);
            if (carryLayerIndex >= 0) playerAnimator.SetLayerWeight(carryLayerIndex, _savedCarryLayerWeight);
            _hasSavedLayerWeights = false;
        }

        if (controller != null)
        {
            controller.IsInFinisher = false;
            controller.DisableMovement = _hadDisableMovementBeforeTakedown;
            _hadDisableMovementBeforeTakedown = false;
        }

        var weightAnim = GetComponent<StarterAssets.Prototype.WeightAnimationScript>();
        if (weightAnim != null)
        {
            weightAnim.ResetForExternalAction();
        }
    }
    private IEnumerator FinishTakedownRoutine()
    {
        yield return ScreenFader.Instance.FadeOut();

        if (currentTarget != null)
        {
            currentTarget.TakedownCamera.gameObject.SetActive(false);

            // Destroy(currentTarget.gameObject);
        }

        controller.IsInFinisher = false;

        yield return ScreenFader.Instance.FadeIn();
    }

    public void TakedownTest()
    {
        if (LayeredSfxPlayer.Instance != null)
        {
            LayeredSfxPlayer.Instance.PlayCombinedClip(
                takedownImpactAudioClip,
                "TakedownImpact",
                currentTarget != null ? currentTarget.transform.position : transform.position,
                audioVolume,
                0.94f,
                1.04f,
                0.2f);
        }

        if (currentTarget != null)
        {
            if (currentTarget.TakedownCamera != null)
            {
                currentTarget.TakedownCamera.gameObject.SetActive(false);
            }

            if (QuestManager.Instance != null && !string.IsNullOrEmpty(takedownObjectiveId) && QuestManager.Instance.IsObjectiveActive(takedownObjectiveId))
            {
                QuestManager.Instance.AddProgress(takedownObjectiveId, 1);
            }

            // Panggil Die() agar musuh mati, kehitung quest, dan badannya hilang setelah beberapa detik
            currentTarget.Die();
            currentTarget = null;
        }

        // Kembalikan UI
        if (DialogueManager.Instance != null && DialogueManager.Instance.uiElementsToHide != null)
        {
            foreach (var uiObj in DialogueManager.Instance.uiElementsToHide)
            {
                if (uiObj != null) uiObj.SetActive(true);
            }
        }

        RestoreTakedownLocks();
    }
}