using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace EscapeRoom
{
    public class Keypad : MonoBehaviour
    {
        [Header("Code secret (4 chiffres)")]
        [SerializeField] private List<int> secretCode = new List<int> { 4, 7, 2, 9 };

        [Header("Affichage 3D & Audio")]
        [SerializeField] private TextMeshPro worldDisplayText;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip beepSound;
        [SerializeField] private AudioClip errorSound;
        [SerializeField] private AudioClip successSound;

        private KeypadModel _model;

        public event Action Solved;
        public event Action<string> DisplayUpdated;
        public event Action<string, bool> FeedbackMessage;

        private void Awake()
        {
            if (secretCode == null || secretCode.Count == 0)
            {
                Debug.LogError($"[Keypad] Configuration manquante sur '{gameObject.name}' : le champ '{nameof(secretCode)}' est vide.", this);
                secretCode = new List<int> { 4, 7, 2, 9 };
            }

            if (worldDisplayText == null)
            {
                Debug.LogError($"[Keypad] Référence manquante sur '{gameObject.name}' : le champ '{nameof(worldDisplayText)}' n'est pas assigné dans l'Inspector.", this);
            }

            _model = new KeypadModel(secretCode);
            UpdateDisplayText(FormatMaskedCode(), Color.cyan);
        }

        public void ReceiveDigit(int digit)
        {
            if (_model == null)
            {
                _model = new KeypadModel(secretCode);
            }

            if (_model.IsSolved)
            {
                return;
            }

            PlayClip(beepSound);
            KeypadAttemptStatus status = _model.EnterDigit(digit);

            switch (status)
            {
                case KeypadAttemptStatus.InProgress:
                {
                    string formatted = FormatMaskedCode();
                    UpdateDisplayText(formatted, Color.cyan);
                    DisplayUpdated?.Invoke(formatted);
                    break;
                }
                case KeypadAttemptStatus.Success:
                {
                    PlayClip(successSound);
                    UpdateDisplayText("OUVERT", Color.green);
                    DisplayUpdated?.Invoke("CODE VALIDE");
                    FeedbackMessage?.Invoke("Code correct ! Le coffre est déverrouillé.", true);
                    Solved?.Invoke();
                    break;
                }
                case KeypadAttemptStatus.WrongCode:
                {
                    PlayClip(errorSound);
                    UpdateDisplayText("ERREUR", Color.red);
                    DisplayUpdated?.Invoke("----");
                    FeedbackMessage?.Invoke("Code incorrect ! Digicode réinitialisé.", false);
                    break;
                }
            }
        }

        private string FormatMaskedCode()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < _model.CodeLength; i++)
            {
                if (i < _model.EnteredDigits.Count)
                {
                    sb.Append(_model.EnteredDigits[i]);
                }
                else
                {
                    sb.Append('_');
                }

                if (i < _model.CodeLength - 1)
                {
                    sb.Append(' ');
                }
            }
            return sb.ToString();
        }

        private void UpdateDisplayText(string text, Color color)
        {
            if (worldDisplayText != null)
            {
                worldDisplayText.text = text;
                worldDisplayText.color = color;
            }
        }

        private void PlayClip(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
    }
}
