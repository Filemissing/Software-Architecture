using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Vector3 target;
    [SerializeField] Vector3 offset;
    [SerializeField] float moveDuration;

    [SerializeField] AnimationCurve XcursorInfluenceFalloff;
    [SerializeField] AnimationCurve YcursorInfluenceFalloff;

    Vector3 velocity;

    private void LateUpdate()
    {
        // rotate towards the destination, not the current position, so lagging behind never flips the camera
        Quaternion baseRotation = Quaternion.LookRotation(-offset);

        Vector2 cursorUV = Input.mousePosition / new Vector2(Screen.width, Screen.height);

        Vector3 lookDirection = -offset;
        lookDirection += baseRotation * Vector3.right * XcursorInfluenceFalloff.Evaluate(cursorUV.x);
        lookDirection += baseRotation * Vector3.up * YcursorInfluenceFalloff.Evaluate(cursorUV.y);

        Quaternion targetRotation = Quaternion.LookRotation(lookDirection);

        float smoothTime = Mathf.Max(moveDuration, 0.0001f);
        transform.position = Vector3.SmoothDamp(transform.position, target + offset, ref velocity, smoothTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 1 - Mathf.Exp(-Time.deltaTime / smoothTime));
    }

    public void SetTarget(Vector3 position) => target = position;
}
