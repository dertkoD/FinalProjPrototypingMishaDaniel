using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlow : MonoBehaviour
{
    public enum State { Gameplay, Paused, Win, Lose }

    [Header("Refs")]
    [SerializeField] private GameTimer timer;
    [SerializeField] private GameObject popupRoot;     
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private GameObject continueButton;

    public State Current { get; private set; } = State.Gameplay;

    private void Start()
    {
        if (popupRoot) popupRoot.SetActive(false);
        Time.timeScale = 1f;
        if (timer != null) { timer.SetHudActive(true); }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Current == State.Gameplay) Pause();
            else if (Current == State.Paused) Resume();
        }
    }

    // === Пауза ===
    public void Pause()
    {
        if (Current != State.Gameplay) return;
        Current = State.Paused;

        if (timer) { timer.StopTimer(); timer.SetHudActive(false); }

        if (popupRoot) popupRoot.SetActive(true);
        continueButton.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (Current != State.Paused) return;
        Current = State.Gameplay;

        continueButton.SetActive(false);
        if (popupRoot) popupRoot.SetActive(false);

        Time.timeScale = 1f;

        if (timer) { timer.StartTimer(); timer.SetHudActive(true); }
    }

    public void Win()
    {
        if (Current == State.Win || Current == State.Lose) return;
        Current = State.Win;

        if (timer) { timer.StopTimer(); timer.SetHudActive(false); }

        if (title) title.text = $"Win! Time: {timer.GetFormattedTime()}";
        if (popupRoot) popupRoot.SetActive(true);
    }

    public void Lose()
    {
        if (Current == State.Win || Current == State.Lose) return;
        Current = State.Lose;

        if (timer) { timer.StopTimer(); timer.SetHudActive(false); }

        if (title) title.text = "Lose";
        if (popupRoot) popupRoot.SetActive(true);

        Time.timeScale = 0f;
    }

    // === Кнопки попапа ===
    public void Restart()
    {
        Time.timeScale = 1f;
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex, LoadSceneMode.Single);
    }

    public void Exit()
    {
        Time.timeScale = 1f;

    #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
    #else
            Application.Quit();
    #endif
    }
}
