using System;
using UnityEngine;

namespace EscapeRoom
{
    public class Interactor : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Inventory inventory;

        [Header("Paramètres Raycast")]
        [SerializeField] private float maxDistance = 2.5f;
        [SerializeField] private LayerMask interactableLayers = ~0;

        private IInteractable _currentTarget;
        private string _lastDisplayedPrompt = string.Empty;

        public Inventory PlayerInventory => inventory;

        public event Action<string> PromptChanged;

        private void Awake()
        {
            if (playerCamera == null)
            {
                Debug.LogError($"[Interactor] Référence manquante sur '{gameObject.name}' : le champ '{nameof(playerCamera)}' n'est pas assigné dans l'Inspector.", this);
                enabled = false;
            }
            if (inventory == null)
            {
                Debug.LogError($"[Interactor] Référence manquante sur '{gameObject.name}' : le champ '{nameof(inventory)}' n'est pas assigné dans l'Inspector.", this);
                enabled = false;
            }
        }

        private void OnDisable()
        {
            ClearTarget();
        }

        private void Update()
        {
            DetectInteractable();

            if (_currentTarget != null && Input.GetKeyDown(KeyCode.E))
            {
                _currentTarget.Interact(this);
                RefreshPrompt();
            }
        }

        private void DetectInteractable()
        {
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactableLayers, QueryTriggerInteraction.Collide))
            {
                IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
                if (interactable != null)
                {
                    _currentTarget = interactable;
                    RefreshPrompt();
                    return;
                }
            }

            ClearTarget();
        }

        private void RefreshPrompt()
        {
            string prompt = _currentTarget != null ? _currentTarget.Prompt : string.Empty;
            if (prompt != _lastDisplayedPrompt)
            {
                _lastDisplayedPrompt = prompt;
                PromptChanged?.Invoke(_lastDisplayedPrompt);
            }
        }

        private void ClearTarget()
        {
            _currentTarget = null;
            if (!string.IsNullOrEmpty(_lastDisplayedPrompt))
            {
                _lastDisplayedPrompt = string.Empty;
                PromptChanged?.Invoke(string.Empty);
            }
        }
    }
}
