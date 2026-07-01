using UnityEngine;

namespace Vbmg.InSet.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonMotor : MonoBehaviour
    {
        [SerializeField] float moveSpeed = 4.2f;
        [SerializeField] float sprintMultiplier = 1.45f;
        [SerializeField] float lookSensitivity = 2f;
        [SerializeField] float gravity = -19.62f;
        [SerializeField] Camera viewCamera;
        [SerializeField] string horizontalAxis = "Horizontal";
        [SerializeField] string verticalAxis = "Vertical";
        [SerializeField] string mouseXAxis = "Mouse X";
        [SerializeField] string mouseYAxis = "Mouse Y";
        [SerializeField] KeyCode sprintKey = KeyCode.LeftShift;

        CharacterController controller;
        float pitch;
        float verticalVelocity;
        bool inputEnabled = true;

        public Camera ViewCamera => viewCamera;
        public bool InputEnabled { get => inputEnabled; set => inputEnabled = value; }

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (viewCamera == null) viewCamera = GetComponentInChildren<Camera>(true);
        }

        void Start()
        {
            if (viewCamera != null && viewCamera.enabled)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        void Update()
        {
            if (!inputEnabled || viewCamera == null || !viewCamera.enabled) return;
            Look();
            Move();
        }

        void Look()
        {
            transform.Rotate(0f, Input.GetAxis(mouseXAxis) * lookSensitivity, 0f);
            pitch = Mathf.Clamp(pitch - Input.GetAxis(mouseYAxis) * lookSensitivity, -82f, 82f);
            viewCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        void Move()
        {
            var input = new Vector2(Input.GetAxisRaw(horizontalAxis), Input.GetAxisRaw(verticalAxis));
            input = Vector2.ClampMagnitude(input, 1f);
            var speed = moveSpeed * (Input.GetKey(sprintKey) ? sprintMultiplier : 1f);
            var horizontal = (transform.right * input.x + transform.forward * input.y) * speed;
            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;
            controller.Move((horizontal + Vector3.up * verticalVelocity) * Time.deltaTime);
        }
    }
}
