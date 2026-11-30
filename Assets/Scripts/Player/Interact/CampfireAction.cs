using UnityEngine;
using UnityEngine.SceneManagement;

public class CampfireAction : MonoBehaviour
{
    [Header("Cooking Settings")]
    [Tooltip("Nama ItemData (itemName) yang wajib dipegang player. Contoh: 'dagingmentah'")]
    public string requiredItemName = "dagingmentah";

    [Tooltip("ID objective quest yang diselesaikan setelah memasak (jika kosong, pindah ke nextSceneName).")]
    public string completeObjectiveId = "obj_NyalakanApi";
    
    [Tooltip("Nama Scene yang akan dimuat setelah berhasil memasak daging (kosongkan jika lanjut quest di scene ini).")]
    public string nextSceneName;

    [Tooltip("Centang ini jika item (daging) ingin dihilangkan dari tangan player setelah berhasil interact")]
    public bool consumeItemOnSuccess = true;

    [Header("Roasting Spit Visual (Tiang Pembakaran Dummy)")]
    public GameObject roastingStandRoot;
    public GameObject rawMeatDummyOnSpit;
    public GameObject cookedMeatDummyOnSpit;
    public ParticleSystem roastSmokeFx;
    public float roastDuration = 1.4f;

    private bool isRoasting = false;

    private void Awake()
    {
        if (rawMeatDummyOnSpit != null) rawMeatDummyOnSpit.SetActive(false);
        if (cookedMeatDummyOnSpit != null) cookedMeatDummyOnSpit.SetActive(false);
    }

    /// <summary>
    /// Fungsi ini dipanggil dari event OnInteract() di script InteractObject
    /// </summary>
    public void TryCookMeat()
    {
        if (isRoasting) return;
        if (!string.IsNullOrEmpty(completeObjectiveId) && QuestManager.Instance != null)
        {
            if (!QuestManager.Instance.IsObjectiveActive(completeObjectiveId))
            {
                return;
            }
        }

        // Cari player di scene
        PlayerItemController playerItem = FindFirstObjectByType<PlayerItemController>();

        if (playerItem != null)
        {
            bool holdsMeat = playerItem.currentItem != null &&
                (string.Equals(playerItem.currentItem.itemName, requiredItemName, System.StringComparison.OrdinalIgnoreCase)
                 || playerItem.currentItem.itemName.IndexOf("daging", System.StringComparison.OrdinalIgnoreCase) >= 0);

            if (holdsMeat)
            {
                Debug.Log($"Berhasil memanggang {playerItem.currentItem.itemName}!");
                
                if (consumeItemOnSuccess)
                {
                    playerItem.ConsumeCurrentItem();
                }

                StartCoroutine(RoastAndCompleteRoutine());
            }
            else
            {
                PlayerInteraction.ShowExternalPrompt("Pegang daging babi mentah untuk dibakar di tiang api unggun!", 2.2f);
                Debug.Log($"Gagal. Player harus memegang {requiredItemName} untuk memasak.");
            }
        }
        else
        {
            Debug.LogError("PlayerItemController tidak ditemukan di scene!");
        }
    }

    private System.Collections.IEnumerator RoastAndCompleteRoutine()
    {
        isRoasting = true;
        if (roastingStandRoot != null) roastingStandRoot.SetActive(true);
        if (rawMeatDummyOnSpit != null) rawMeatDummyOnSpit.SetActive(true);
        if (cookedMeatDummyOnSpit != null) cookedMeatDummyOnSpit.SetActive(false);
        if (roastSmokeFx != null) roastSmokeFx.Play();

        PlayerInteraction.ShowExternalPrompt("Membakar daging di atas api unggun...", roastDuration);
        yield return new WaitForSeconds(roastDuration);

        if (rawMeatDummyOnSpit != null) rawMeatDummyOnSpit.SetActive(false);
        if (cookedMeatDummyOnSpit != null) cookedMeatDummyOnSpit.SetActive(true);

        if (!string.IsNullOrEmpty(completeObjectiveId) && QuestManager.Instance != null)
        {
            if (QuestManager.Instance.IsObjectiveActive(completeObjectiveId))
            {
                QuestManager.Instance.AddProgress(completeObjectiveId, 1);
            }
        }

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            if (GameSceneManager.Instance != null)
            {
                GameSceneManager.Instance.ChangeScene(nextSceneName);
            }
            else
            {
                StartCoroutine(LoadSceneAsyncFallback(nextSceneName));
            }
        }
        else
        {
            PlayerInteraction.ShowExternalPrompt("Daging babi matang! Antarkan kabar ini kepada Nenek.", 2.8f);
        }

        isRoasting = false;
    }

    private System.Collections.IEnumerator LoadSceneAsyncFallback(string sceneName)
    {
        if (ScreenFader.Instance != null)
        {
            yield return StartCoroutine(ScreenFader.Instance.FadeOut());
        }

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }

        asyncLoad.allowSceneActivation = true;
    }
}
