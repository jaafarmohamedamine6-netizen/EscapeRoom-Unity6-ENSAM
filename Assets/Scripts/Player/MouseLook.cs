using UnityEngine;

namespace EscapeRoom
{
    public class MouseLook : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private Transform cameraTransform;

        [Header("Sensibilité")]
        [SerializeField] private float mouseSensitivity = 2.2f;
        [SerializeField] private float minPitch = -85f;
        [SerializeField] private float maxPitch = 85f;

        private float _pitch;
        private bool _lookEnabled;

        private void Awake()
        {
            if (cameraTransform == null)
            {
                Debug.LogError($"[MouseLook] Référence manquante sur '{gameObject.name}' : le champ '{nameof(cameraTransform)}' n'est pas assigné dans l'Inspector.", this);
                enabled = false;
            }
        }

        public void SetLookEnabled(bool isEnabled)
        {
            _lookEnabled = isEnabled;
        }

        private void Update()
        {
            if (!_lookEnabled || cameraTransform == null)
            {
                return;
            }

            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            _pitch -= mouseY;
            _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);

            cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            transform.Rotate(Vector3.up * mouseX);
        }
    }
}
