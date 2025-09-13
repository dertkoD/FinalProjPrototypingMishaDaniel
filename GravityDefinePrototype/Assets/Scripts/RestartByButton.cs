using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartByButton : MonoBehaviour
{
    [SerializeField] private KeyCode key = KeyCode.R;

    private void Update()
    {
        if (Input.GetKeyDown(key))
            Restart();
    }

    public void Restart()
    {
        Time.timeScale = 1f; 
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex, LoadSceneMode.Single);
    }
}
