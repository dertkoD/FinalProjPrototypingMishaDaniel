using UnityEngine;

public class WinZone : MonoBehaviour
{
    [SerializeField] private GameFlow gameFlow;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (!gameFlow) gameFlow = FindObjectOfType<GameFlow>();
        gameFlow?.Win();
    }
}
