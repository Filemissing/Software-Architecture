using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Vector3 target;
    [SerializeField] Vector3 offset;
    [SerializeField] float moveDuration;

    [SerializeField] AnimationCurve XcursorInfluenceFalloff;
    [SerializeField] AnimationCurve YcursorInfluenceFalloff;

    Vector3 velocity; // used by SmoothDamp

    private void LateUpdate()
    {
        // base the rotation on where the camera is going (target + offset), not where it currently is.
        // Using the current position made the camera turn around while it lagged behind a target in the -z direction.
        Quaternion baseRotation = Quaternion.LookRotation(-offset);

        Vector2 cursorUV = Input.mousePosition / new Vector2(Screen.width, Screen.height);

        Vector3 lookDirection = -offset;
        lookDirection += baseRotation * Vector3.right * XcursorInfluenceFalloff.Evaluate(cursorUV.x);
        lookDirection += baseRotation * Vector3.up * YcursorInfluenceFalloff.Evaluate(cursorUV.y);

        Quaternion targetRotation = Quaternion.LookRotation(lookDirection);

        // frame-rate independent smoothing
        float smoothTime = Mathf.Max(moveDuration, 0.0001f);
        transform.position = Vector3.SmoothDamp(transform.position, target + offset, ref velocity, smoothTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 1 - Mathf.Exp(-Time.deltaTime / smoothTime));
    }

    public void SetTarget(Vector3 position) => target = position;
}
