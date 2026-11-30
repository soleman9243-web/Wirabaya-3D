using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Guard pengganggu selama tahap Nyusun api unggun di Tutorial:
/// berpatroli di sekitar tumpukan kayu & CampfireBuilder, mengganggu jika player ceroboh,
/// namun tidak membunuh/softlock player dan mundur setelah api unggun selesai.
/// </summary>
public class TutorialNyusunDisruptor : MonoBehaviour
{
    [Header("Tutorial Phase Gate")]
    public string collectObjectiveId = "obj_Tut_KumpulKayu";
    public string buildObjectiveId = "obj_Tut_TaruhKayu";

    [Header("Recovery (Anti-Softlock)")]
    public float knockDownRecoverDelay = 5.5f;

    private EnemyAI enemyAi;
    private EnemyPatrol enemyPatrol;
    private NavMeshAgent agent;
    private EnemyWeapon weapon;
    private bool wasPhaseActive = false;
    private bool recovering = false;
    private Vector3 startPos;
    private Quaternion startRot;

    private void Awake()
    {
        enemyAi = GetComponent<EnemyAI>();
        enemyPatrol = GetComponent<EnemyPatrol>();
        agent = GetComponent<NavMeshAgent>();
        weapon = GetComponentInChildren<EnemyWeapon>(true);
        startPos = transform.position;
        startRot = transform.rotation;

        if (weapon != null) weapon.damage = 4f;
    }

    private void Update()
    {
        if (QuestManager.Instance == null || QuestManager.Instance.currentQuest == null) return;

        bool buildDone = QuestManager.Instance.HasCompletedObjective(buildObjectiveId);
        if (buildDone)
        {
            if (gameObject.activeSelf)
            {
                if (enemyAi != null && enemyAi.weaponCollider != null) enemyAi.weaponCollider.enabled = false;
                gameObject.SetActive(false);
            }
            return;
        }

        bool phaseActive = QuestManager.Instance.HasObjectiveProgress(collectObjectiveId, 0)
            && (QuestManager.Instance.IsObjectiveActive(collectObjectiveId)
                || QuestManager.Instance.IsObjectiveActive(buildObjectiveId)
                || QuestManager.Instance.HasCompletedObjective(collectObjectiveId));

        if (phaseActive && !wasPhaseActive)
        {
            wasPhaseActive = true;
            if (enemyAi != null) enemyAi.isAlerted = false;
        }

        // Jika HP Guard pengganggu turun hampir habis saat nyusun, biarkan mundur sejenak lalu pulih agar tidak softlock
        if (enemyAi != null && !enemyAi.isDead && enemyAi.currentHealth <= 5f && !recovering)
        {
            StartCoroutine(PauseDisruptorRoutine());
        }
    }

    private IEnumerator PauseDisruptorRoutine()
    {
        recovering = true;
        if (enemyAi != null)
        {
            enemyAi.TriggerStagger();
            enemyAi.isAlerted = false;
        }
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.ResetPath();
            agent.SetDestination(startPos);
        }

        yield return new WaitForSeconds(knockDownRecoverDelay);

        if (enemyAi != null && !enemyAi.isDead)
        {
            transform.SetPositionAndRotation(startPos, startRot);
        }
        recovering = false;
    }
}
