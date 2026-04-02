using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Transform cam;
    public float mouseSensitivity = 100f;
    public float moveSpeed = 5f;

    public AudioSource walkAudio;   // 👈 WALK SOUND

    float xRotation = 0f;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (walkAudio != null)
            walkAudio.loop = true;   // walking sound loop
    }

    void Update()
    {
        // ===== MOUSE LOOK =====
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -45f, 45f);

        cam.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // ===== MOVEMENT =====
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = transform.right * h + transform.forward * v;
        rb.linearVelocity = new Vector3(
            move.x * moveSpeed,
            rb.linearVelocity.y,
            move.z * moveSpeed
        );

        // ===== WALK AUDIO =====
        if ((h != 0 || v != 0) && !walkAudio.isPlaying)
        {
            walkAudio.Play();
        }
        else if (h == 0 && v == 0 && walkAudio.isPlaying)
        {
            walkAudio.Stop();
        }
    }
}
