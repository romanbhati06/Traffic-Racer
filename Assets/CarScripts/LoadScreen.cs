using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class LoadScreen : MonoBehaviour
{
    [Header("UI")]
    public GameObject loadingPanel;
    public Slider loadingSlider;
    public Text loadingText;
    [Header("Loading Timing")]
    [SerializeField] private float minimumLoadTime = 2.5f; 
    [SerializeField] private float startPercent = 0.1f;
        
    void Start()
    {
        loadingPanel.SetActive(false);
    }
    public void LoadLevel(string sceneName)
    {
        loadingPanel.SetActive(true);
        StartCoroutine(LoadSceneAsync(sceneName));
    }
    IEnumerator LoadSceneAsync(string sceneName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        float timer = 0f;
        float displayedProgress = startPercent;

        // Force UI to start from 0 or 10%
        loadingSlider.value = startPercent;
        loadingText.text = Mathf.RoundToInt(startPercent * 100f) + " %";

        while (operation.progress < 0.9f || timer < minimumLoadTime)
        {
            timer += Time.deltaTime;

            // Normalize Unity progress (0–1)
            float realProgress = Mathf.Clamp01(operation.progress / 0.9f);

            // Smooth UI progress (independent from Unity jump)
            displayedProgress = Mathf.MoveTowards(
                displayedProgress,
                realProgress,
                Time.deltaTime * 0.35f
            );

            // Cap at 99%
            displayedProgress = Mathf.Min(displayedProgress, 0.99f);

            loadingSlider.value = displayedProgress;
            loadingText.text = Mathf.RoundToInt(displayedProgress * 100f) + " %";

            yield return null;
        }

        // Hold at 99%
        loadingSlider.value = 0.99f;
        loadingText.text = "99 %";

        yield return new WaitForSeconds(0.3f);
        operation.allowSceneActivation = true;
    }


}
