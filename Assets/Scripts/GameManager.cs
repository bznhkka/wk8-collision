
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance => instance;
    private static GameManager instance;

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

    public void FailGame()
    {
        Debug.Log("Game failed");

        // Restart the scene.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
