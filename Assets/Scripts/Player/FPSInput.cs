using UnityEngine;

namespace EscapeRoom
{
    [RequireComponent(typeof(CharacterController))]
    public class FPSInput : MonoBehaviour
    {
        [Header("Paramètres de déplacement")]
        [SerializeField] private float moveSpeed = 4.5f;
        [SerializeField] private float gravity = -19.62f;

        private CharacterController _controller;
        private float _verticalVelocity;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (_controller == null)
            {
                Debug.LogError($"[FPSInput] Composant manquant sur '{gameObject.name}' : '{nameof(_controller)}' (CharacterController) introuvable.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            float horizontal = ReadHorizontalInput();
            float vertical = ReadVerticalInput();

            Vector3 moveDirection = (transform.right * horizontal + transform.forward * vertical);
            if (moveDirection.sqrMagnitude > 1f)
            {
                moveDirection.Normalize();
            }

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }

            _verticalVelocity += gravity * Time.deltaTime;

            Vector3 finalVelocity = moveDirection * moveSpeed + Vector3.up * _verticalVelocity;
            _controller.Move(finalVelocity * Time.deltaTime);
        }

        private float ReadHorizontalInput()
        {
            float value = 0f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) value += 1f;
            if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) value -= 1f;
            return Mathf.Clamp(value, -1f, 1f);
        }

        private float ReadVerticalInput()
        {
            float value = 0f;
            if (Input.GetKey(KeyCode.Z) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) value += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) value -= 1f;
            return Mathf.Clamp(value, -1f, 1f);
        }
    }
}
