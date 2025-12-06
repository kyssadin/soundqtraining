using System.Collections;
using System.Collections.Generic;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    public float speed = 8f;
    public float gravity = -9.81f;

    [SerializeField] Camera playerCamera;

    Vector3 velocity;
    bool isGrounded;

    public Vector2 movementDir;
    public InputActionReference moveAction;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("Zoom")]
    public InputActionReference rmbAction;
    public float defaultFOV = 60f;
    public float zoomFOV = 40f;
    public float zoomSpeed = 10f;
    private bool isZooming = false;


    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (playerCamera != null)
            defaultFOV = playerCamera.fieldOfView;
    }

    private void OnEnable()
    {
        rmbAction.action.performed += OnRMBDown;
        rmbAction.action.canceled += OnRMBUp;
    }

    private void OnDisable()
    {
        rmbAction.action.performed -= OnRMBDown;
        rmbAction.action.canceled -= OnRMBUp;
    }

    private void OnRMBDown(InputAction.CallbackContext ctx)
    {
        isZooming = true;
    }

    private void OnRMBUp(InputAction.CallbackContext ctx)
    {
        isZooming = false;
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        movementDir = moveAction.action.ReadValue<Vector2>();

        float x = movementDir.x;
        float z = movementDir.y;

        Vector3 move = transform.right * x + transform.forward * z;

        controller.Move(move * speed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);

        float targetFOV = isZooming ? zoomFOV : defaultFOV;
        playerCamera.fieldOfView = Mathf.Lerp(
            playerCamera.fieldOfView,
            targetFOV,
            zoomSpeed * Time.deltaTime
        );

    }
}
