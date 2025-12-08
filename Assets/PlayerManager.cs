using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;
    public float upDownRange = 80f;

    [Header("Cameras")]
    public Camera firstPersonCam;
    public bool camShakeToggle = false;
    public bool camLock = false;
    public float camShakeTensity = 0.2f;
    public float camShakeFade = 1.5f;
    public float camShakeDur = 0f;

    private Vector3 camOriginalPos;
    private CharacterController characterController;
    private float verticalRotation;
    private bool isFirstPerson = true;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Store the camera’s original local position
        camOriginalPos = firstPersonCam.transform.localPosition;
    }

    void Update()
    {
        HandleMovement();
        HandleRotation();

        if (Input.GetKeyDown(KeyCode.V))
        {
            isFirstPerson = !isFirstPerson;
        }

        // Run shake each frame
        camShake();
    }

    void HandleMovement()
    {
        float inputX = Input.GetAxis("Horizontal");
        float inputY = Input.GetAxis("Vertical");

        Vector3 move = transform.right * inputX + transform.forward * inputY;
        characterController.SimpleMove(move * moveSpeed);

        // Trigger shake only if moving
        if ((inputX != 0 || inputY != 0) && camShakeToggle)
        {
            TriggerShake(0.1f); // short shake burst while moving
        }
    }

    void HandleRotation()
    {
        if (camLock) return;
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -upDownRange, upDownRange);

        if (isFirstPerson)
        {
            firstPersonCam.transform.localRotation = Quaternion.Euler(verticalRotation, 0, 0);
        }
    }

    void camShake()
    {
        if (camShakeDur > 0 && camShakeToggle)
        {
            firstPersonCam.transform.localPosition = camOriginalPos + Random.insideUnitSphere * camShakeTensity;
            camShakeDur -= Time.deltaTime * camShakeFade;
        }
        else
        {
            camShakeDur = 0f;
            firstPersonCam.transform.localPosition = camOriginalPos;
        }
    }

    void TriggerShake(float duration)
    {
        camShakeDur = duration;
    }
}

