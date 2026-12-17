using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Movement settings")]
    public float moveSpeed = 2f;
    public float sprintMultiplier = 2f;

    [Header("View settings")]
    public float mouseSensitivity = 2f;
    public float minPitch = -60f;
    public float maxPitch = 60f;

    private float yaw;
    private float pitch;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 euler = transform.eulerAngles;
        yaw = euler.y;
        pitch = euler.x;
        if (pitch > 180f) {
            pitch -= 360f;
        }
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;

        if (keyboard == null || mouse == null) {
            return;
        }

        Vector2 mouseDelta = mouse.delta.ReadValue();
        float mouseX = mouseDelta.x * mouseSensitivity * Time.deltaTime;
        float mouseY = mouseDelta.y * mouseSensitivity * Time.deltaTime;

        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        float h = 0f;
        float v = 0f;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) {
            h -= 1f;
        }
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) {
            h += 1f;
        }
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) {
            v -= 1f;
        }
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) {
            v += 1f;
        }

        Vector3 moveDir = transform.right * h + transform.forward * v;
        moveDir.y = 0f;
        moveDir.Normalize();

        float speed = moveSpeed;
        if (keyboard.leftShiftKey.isPressed) {
            speed *= sprintMultiplier;
        }

        transform.position += moveDir * speed * Time.deltaTime;
    }
}
