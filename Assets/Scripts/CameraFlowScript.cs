
using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraFlow : MonoBehaviour
{
    public Transform Player;
    public Vector3 offset;
    [Tooltip("The world-space Y coordinate that the bottom edge of the camera may not cross.")]
    public float bottomBoundaryY = -1.078f;

    private Camera cameraComponent;
    private float fallthreshold = -10f;

    private void Awake()
    {
        cameraComponent = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (Player == null)
            return;

        float targetY = Player.position.y + offset.y;
        if (cameraComponent != null && cameraComponent.orthographic)
        {
            float minimumCameraY = bottomBoundaryY + cameraComponent.orthographicSize;
            targetY = Mathf.Max(targetY, minimumCameraY);
        }

        transform.position = new Vector3(offset.x, targetY, offset.z);

        if (Player.position.y < fallthreshold)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
