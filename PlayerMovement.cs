using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Speeds")]
    public float walkSpeed = 3.0f;
    public float runSpeed = 7.0f;
    public float rotationSpeed = 10f; 
    public float mouseSensitivity = 1.0f; // Lowered to fix "rotating too much"

    [Header("Camera & FOV")]
    public Camera playerCamera;
    public Transform cameraPivot;
    public float normalFOV = 60f;
    public float runFOV = 75f;

    [Header("Physics")]
    public float jumpHeight = 2.5f;
    public float gravity = -35f; // THIS WAS MISSING

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;
    private float xRotation = 0f;
    private bool isJumping = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        if (playerCamera == null) playerCamera = Camera.main;
        
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 1. MOUSE LOOK (Camera Vertical Look)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -60f, 60f);
        cameraPivot.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 2. PLAYER ROTATION (Horizontal)
        transform.Rotate(Vector3.up * mouseX);

        // 3. INPUT
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        bool isMoving = (new Vector2(h, v).magnitude > 0.1f);
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && v > 0.1f;

        // 4. FOV LERP
        float targetFOV = (isMoving && isRunning) ? runFOV : normalFOV;
        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, 5f * Time.deltaTime);

        // 5. MOVEMENT
        float speed = isRunning ? runSpeed : walkSpeed;
        Vector3 move = transform.right * h + transform.forward * v;
        controller.Move(move.normalized * speed * Time.deltaTime);

        // 6. JUMP & GRAVITY
        if (controller.isGrounded)
        {
            if (velocity.y < 0) velocity.y = -2f;
            if (Input.GetKeyDown(KeyCode.LeftControl) && isMoving && !isJumping)
            {
                StartCoroutine(HandleJump());
            }
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // 7. ANIMATOR SPEED (Walk Fix)
        float targetSpeed = 0f;
        if (isMoving) targetSpeed = isRunning ? 1.0f : 0.5f;

        // We use 0.25f DampTime to force the value to slide through 0.5 (Walk) 
        // instead of snapping straight to 1.0 (Run).
        animator.SetFloat("Speed", targetSpeed, 0.25f, Time.deltaTime);
    }

    IEnumerator HandleJump()
    {
        isJumping = true;
        animator.SetBool("isJumping", true);
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        yield return new WaitForSeconds(0.3f);
        animator.SetBool("isJumping", false);

        yield return new WaitUntil(() => controller.isGrounded);
        isJumping = false;
    }
}