using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance => instance;
    private static GameManager instance;

    // Several Fail overlaps can be reported in the same physics step; restart only once.
    private bool isFailing;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isFailing = false;
    }

    public void FailGame()
    {
        if (isFailing) return;
        isFailing = true;

        Debug.Log("Game failed");

        // Restart the scene.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
