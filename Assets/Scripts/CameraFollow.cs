using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;   // ссылка на игрока
    public Vector3 offset;     // смещение камеры относительно игрока
    public float smoothSpeed = 0.125f; // скорость сглаживания

    void LateUpdate()
    {
        if (player == null) return;

        // желаемая позиция камеры (позиция игрока + смещение)
        Vector3 desiredPosition = player.position + offset;

        // сглаженное перемещение
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // применяем позицию
        transform.position = smoothedPosition;

        // можно направить камеру на игрока
        transform.LookAt(player);
    }
}
