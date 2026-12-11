using System.Collections;
using UnityEngine;

namespace EscapeRoom
{
    public class KeypadButton : MonoBehaviour, IInteractable
    {
        [Header("Configuration du bouton")]
        [Range(0, 9)]
        [SerializeField] private int digit;
        [SerializeField] private Keypad keypad;

        private Vector3 _initialLocalPos;
        private bool _isAnimating;

        public string Prompt => $"Appuyez sur E : Touche {digit}";

        private void Awake()
        {
            _initialLocalPos = transform.localPosition;

            if (keypad == null)
            {
                Debug.LogError($"[KeypadButton] Référence manquante sur '{gameObject.name}' : le champ '{nameof(keypad)}' n'est pas assigné dans l'Inspector.", this);
                enabled = false;
            }
        }

        public void Interact(Interactor who)
        {
            if (keypad == null)
            {
                return;
            }

            keypad.ReceiveDigit(digit);

            if (!_isAnimating)
            {
                StartCoroutine(PressAnimationCoroutine());
            }
        }

        private IEnumerator PressAnimationCoroutine()
        {
            _isAnimating = true;
            Vector3 pressedPos = _initialLocalPos + Vector3.back * 0.012f;
            float duration = 0.08f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                transform.localPosition = Vector3.Lerp(_initialLocalPos, pressedPos, elapsed / duration);
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                transform.localPosition = Vector3.Lerp(pressedPos, _initialLocalPos, elapsed / duration);
                yield return null;
            }

            transform.localPosition = _initialLocalPos;
            _isAnimating = false;
        }
    }
}
