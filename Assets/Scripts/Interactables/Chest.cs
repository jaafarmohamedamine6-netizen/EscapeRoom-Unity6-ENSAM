using System.Collections;
using UnityEngine;

namespace EscapeRoom
{
    public class Chest : MonoBehaviour, IInteractable
    {
        [Header("Références")]
        [SerializeField] private Keypad keypad;
        [SerializeField] private Transform lidHinge;
        [SerializeField] private Collider exitKeyCollider;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip openSound;

        [Header("Animation")]
        [SerializeField] private float openAngle = 95f;
        [SerializeField] private float openDuration = 1.0f;

        private DoorState _state = DoorState.Locked;

        public string Prompt => _state == DoorState.Locked ? "Coffre verrouillé — Entrez le code sur le digicode" : string.Empty;

        private void Awake()
        {
            if (keypad == null)
                Debug.LogError($"[Chest] Référence manquante sur '{gameObject.name}' : le champ '{nameof(keypad)}' n'est pas assigné dans l'Inspector.", this);
            if (lidHinge == null)
                Debug.LogError($"[Chest] Référence manquante sur '{gameObject.name}' : le champ '{nameof(lidHinge)}' n'est pas assigné dans l'Inspector.", this);
            if (exitKeyCollider == null)
                Debug.LogError($"[Chest] Référence manquante sur '{gameObject.name}' : le champ '{nameof(exitKeyCollider)}' n'est pas assigné dans l'Inspector.", this);
            else
                exitKeyCollider.enabled = false;
        }

        private void OnEnable()
        {
            if (keypad != null)
            {
                keypad.Solved += HandleKeypadSolved;
            }
        }

        private void OnDisable()
        {
            if (keypad != null)
            {
                keypad.Solved -= HandleKeypadSolved;
            }
        }

        public void Interact(Interactor who)
        {
        }

        private void HandleKeypadSolved()
        {
            if (_state != DoorState.Locked)
            {
                return;
            }

            StartCoroutine(OpenLidCoroutine());
        }

        private IEnumerator OpenLidCoroutine()
        {
            _state = DoorState.Opening;

            if (audioSource != null && openSound != null)
            {
                audioSource.PlayOneShot(openSound);
            }

            if (lidHinge != null)
            {
                Quaternion startRot = lidHinge.localRotation;
                Quaternion endRot = startRot * Quaternion.Euler(openAngle, 0f, 0f);
                float elapsed = 0f;
                float duration = Mathf.Max(0.01f, openDuration);

                while (elapsed < duration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.Clamp01(elapsed / duration);
                    lidHinge.localRotation = Quaternion.Slerp(startRot, endRot, t);
                    yield return null;
                }

                lidHinge.localRotation = endRot;
            }

            _state = DoorState.Open;

            if (exitKeyCollider != null)
            {
                exitKeyCollider.enabled = true;
            }
        }
    }
}
