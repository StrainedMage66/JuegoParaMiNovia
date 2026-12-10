using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoaderManager : MonoBehaviour
{
    public static SceneLoaderManager Instance { get; private set; }

    [SerializeField] private string loadingSceneName = "1_Loading";
    [SerializeField] private float minimumLoadingTime = 1.8f;

    public static string TargetScene { get; private set; }
    public float LoadingProgress { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadSceneViaLoadingScreen(string destinationScene)
    {
        TargetScene = destinationScene;
        LoadingProgress = 0f;
        SceneManager.LoadScene(loadingSceneName);
    }

    public IEnumerator LoadTargetSceneAsync()
    {
        if (string.IsNullOrEmpty(TargetScene)) yield break;

        AsyncOperation operation = SceneManager.LoadSceneAsync(TargetScene);
        operation.allowSceneActivation = false;

        float elapsed = 0f;

        while (!operation.isDone)
        {
            elapsed += Time.deltaTime;
            float rawProgress = Mathf.Clamp01(operation.progress / 0.9f);
            float timeProgress = Mathf.Clamp01(elapsed / minimumLoadingTime);
            LoadingProgress = Mathf.Min(rawProgress, timeProgress);

            if (operation.progress >= 0.9f && elapsed >= minimumLoadingTime)
            {
                LoadingProgress = 1f;
                operation.allowSceneActivation = true;
            }
            yield return null;
        }
    }
}