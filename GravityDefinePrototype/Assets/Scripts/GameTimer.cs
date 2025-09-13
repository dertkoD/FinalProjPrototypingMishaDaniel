using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI hudText;
    private float elapsed;
    private bool running;

    private void Awake()
    {
        ResetTimer();
        StartTimer();
    }

    private void Update()
    {
        if (!running) return;
        elapsed += Time.deltaTime;
        if (hudText) hudText.text = Format(elapsed);
    }

    public void StartTimer()  => running = true;
    public void StopTimer()   => running = false;

    public void ResetTimer()
    {
        elapsed = 0f;
        if (hudText) hudText.text = Format(elapsed);
    }

    public string GetFormattedTime() => Format(elapsed);

    public void SetHudActive(bool active)
    {
        if (hudText) hudText.gameObject.SetActive(active);
    }

    private static string Format(float t)
    {
        int m = (int)(t / 60f);
        int s = (int)(t % 60f);
        int ms = (int)((t - Mathf.Floor(t)) * 1000f);
        return $"{m:00}:{s:00}.{ms:000}";
    }
}
