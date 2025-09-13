using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [SerializeField] private Transform target;                 
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10f); 
    private void LateUpdate()
    {
        if (!target) return;
        transform.position = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            offset.z
        );
    }
}
