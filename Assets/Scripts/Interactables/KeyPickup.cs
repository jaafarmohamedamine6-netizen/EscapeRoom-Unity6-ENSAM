using UnityEngine;

namespace EscapeRoom
{
    public class KeyPickup : MonoBehaviour, IInteractable
    {
        [Header("Identité de la clé")]
        [SerializeField] private string itemId = "SmallKey";
        [SerializeField] private string displayName = "Petite clé";
        [SerializeField] private AudioClip pickupSound;

        private bool _isCollected;

        public string Prompt => _isCollected ? string.Empty : $"Appuyez sur E pour ramasser : {displayName}";

        private void Awake()
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                Debug.LogError($"[KeyPickup] Configuration invalide sur '{gameObject.name}' : le champ '{nameof(itemId)}' est vide dans l'Inspector.", this);
            }
        }

        public void Interact(Interactor who)
        {
            if (_isCollected || who == null || who.PlayerInventory == null)
            {
                return;
            }

            _isCollected = true;
            who.PlayerInventory.AddItem(itemId, 1);

            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(pickupSound, transform.position, 0.85f);
            }

            Destroy(gameObject);
        }
    }
}
