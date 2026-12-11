using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 4.2f, -6.5f);
    [SerializeField] private float tiltAngle = 16f;
    [SerializeField] private float followSpeed = 8f;

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Quaternion playerTurn = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
        Vector3 wantedPosition = target.position + playerTurn * offset;
        Quaternion wantedRotation = Quaternion.Euler(tiltAngle, target.eulerAngles.y, 0f);

        float step = followSpeed * Time.deltaTime;
        transform.position = Vector3.Lerp(transform.position, wantedPosition, step);
        transform.rotation = Quaternion.Slerp(transform.rotation, wantedRotation, step);
    }
}