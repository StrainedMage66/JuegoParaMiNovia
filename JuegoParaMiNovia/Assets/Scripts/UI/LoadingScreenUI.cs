using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenUI : MonoBehaviour
{
    [SerializeField] private Slider progressSlider;

    private IEnumerator Start()
    {
        if (SceneLoaderManager.Instance == null) yield break;
        StartCoroutine(SceneLoaderManager.Instance.LoadTargetSceneAsync());
        while (SceneLoaderManager.Instance.LoadingProgress < 1f)
        {
            if (progressSlider != null)
                progressSlider.value = SceneLoaderManager.Instance.LoadingProgress;
            yield return null;
        }
    }
}