using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class SceneTransitionManager : MonoBehaviour
{
    private static SceneTransitionManager _instance;
    public static SceneTransitionManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<SceneTransitionManager>();
#if UNITY_EDITOR
                if (_instance == null && Application.isPlaying)
                {
                    GameObject prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/SceneTransitionManager.prefab");
                    if (prefab != null)
                    {
                        GameObject obj = Instantiate(prefab);
                        obj.name = prefab.name;
                        _instance = obj.GetComponent<SceneTransitionManager>();
                    }
                }
#endif
            }
            return _instance;
        }
    }

    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private float _defaultDuration = 0.5f;

    private bool _isTransitioning = false;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadScene(string sceneName, float duration = -1f)
    {
        if (_isTransitioning || string.IsNullOrEmpty(sceneName)) return;

        float dur = duration > 0f ? duration : _defaultDuration;
        StartCoroutine(TransitionRoutine(sceneName, dur));
    }

    public void ReloadCurrentScene(float duration = -1f)
    {
        LoadScene(SceneManager.GetActiveScene().name, duration);
    }

    private IEnumerator TransitionRoutine(string sceneName, float duration)
    {
        _isTransitioning = true;
        _canvasGroup.blocksRaycasts = true;

        // Fade out (màn hình tối dần)
        yield return _canvasGroup.DOFade(1f, duration).SetUpdate(true).WaitForCompletion();

        // Nạp Scene mới
        yield return SceneManager.LoadSceneAsync(sceneName);
        Time.timeScale = 1f;

        // Fade in (màn hình sáng dần)
        yield return _canvasGroup.DOFade(0f, duration).SetUpdate(true).WaitForCompletion();

        _canvasGroup.blocksRaycasts = false;
        _isTransitioning = false;
    }
}
