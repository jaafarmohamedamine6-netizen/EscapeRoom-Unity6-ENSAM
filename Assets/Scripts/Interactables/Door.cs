using System;
using System.Collections;
using UnityEngine;

namespace EscapeRoom
{
    public enum DoorState
    {
        Locked,
        Closed,
        Opening,
        Open
    }

    public class Door : MonoBehaviour, IInteractable
    {
        [Header("Configuration de la porte")]
        [SerializeField] private string doorName = "Armoire";
        [SerializeField] private string requiredItem = "SmallKey";
        [SerializeField] private DoorState state = DoorState.Locked;

        [Header("Animation de rotation")]
        [SerializeField] private Transform hingeTransform;
        [SerializeField] private float openAngle = 90f;
        [SerializeField] private float openDuration = 1.0f;

        [Header("Références")]
        [SerializeField] private Inventory playerInventory;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip openSound;
        [SerializeField] private AudioClip lockedSound;

        public event Action<string> StatusFeedback;

        public string Prompt
        {
            get
            {
                if (state == DoorState.Opening || state == DoorState.Open)
                {
                    return string.Empty;
                }

                if (state == DoorState.Locked && !HasRequiredKey(playerInventory))
                {
                    return "Verrouillé";
                }

                return $"Appuyez sur E pour ouvrir ({doorName})";
            }
        }

        private void Awake()
        {
            if (hingeTransform == null)
                Debug.LogError($"[Door] Référence manquante sur '{gameObject.name}' : le champ '{nameof(hingeTransform)}' n'est pas assigné dans l'Inspector.", this);
            if (playerInventory == null)
                Debug.LogError($"[Door] Référence manquante sur '{gameObject.name}' : le champ '{nameof(playerInventory)}' n'est pas assigné dans l'Inspector.", this);
        }

        public void Interact(Interactor who)
        {
            if (state == DoorState.Opening || state == DoorState.Open)
            {
                return;
            }

            Inventory inv = (who != null && who.PlayerInventory != null) ? who.PlayerInventory : playerInventory;

            if (state == DoorState.Locked)
            {
                if (!HasRequiredKey(inv))
                {
                    PlaySound(lockedSound);
                    StatusFeedback?.Invoke("Verrouillé");
                    return;
                }

                state = DoorState.Closed;
            }

            if (hingeTransform != null)
            {
                StartCoroutine(OpenDoorCoroutine());
            }
        }

        private bool HasRequiredKey(Inventory inv)
        {
            if (string.IsNullOrEmpty(requiredItem))
            {
                return true;
            }

            return inv != null && inv.HasItem(requiredItem);
        }

        private IEnumerator OpenDoorCoroutine()
        {
            state = DoorState.Opening;
            PlaySound(openSound);
            StatusFeedback?.Invoke($"{doorName} déverrouillée !");

            Quaternion startRotation = hingeTransform.localRotation;
            Quaternion targetRotation = startRotation * Quaternion.Euler(0f, openAngle, 0f);

            float elapsed = 0f;
            float duration = Mathf.Max(0.01f, openDuration);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                hingeTransform.localRotation = Quaternion.Slerp(startRotation, targetRotation, t);
                yield return null;
            }

            hingeTransform.localRotation = targetRotation;
            state = DoorState.Open;
        }

        private void PlaySound(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
    }
}
