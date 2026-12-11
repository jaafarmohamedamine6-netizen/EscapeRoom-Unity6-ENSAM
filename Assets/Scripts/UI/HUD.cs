using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EscapeRoom
{
    public class HUD : MonoBehaviour
    {
        [Header("Références Systèmes")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private Interactor interactor;
        [SerializeField] private Inventory inventory;
        [SerializeField] private Keypad keypad;
        [SerializeField] private Door cabinetDoor;
        [SerializeField] private Door exitDoor;
        [SerializeField] private SecretNote secretNote;

        [Header("Panneaux UI")]
        [SerializeField] private GameObject startPanel;
        [SerializeField] private GameObject gameplayPanel;
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private GameObject noteOverlayPanel;

        [Header("Boutons UI")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button closeNoteButton;

        [Header("Textes TextMeshPro")]
        [SerializeField] private TextMeshProUGUI promptText;
        [SerializeField] private TextMeshProUGUI feedbackText;
        [SerializeField] private TextMeshProUGUI inventoryText;
        [SerializeField] private TextMeshProUGUI clueHintText;
        [SerializeField] private TextMeshProUGUI keypadStatusText;
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI victoryTimeText;
        [SerializeField] private TextMeshProUGUI noteTitleText;
        [SerializeField] private TextMeshProUGUI noteBodyText;

        private float _feedbackClearTimer;

        private void Awake()
        {
            ValidateReferences();
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.StateChanged += HandleGameStateChanged;
                gameManager.VictoryAchieved += HandleVictoryAchieved;
            }
            if (interactor != null)
            {
                interactor.PromptChanged += HandlePromptChanged;
            }
            if (inventory != null)
            {
                inventory.ItemAdded += HandleItemAdded;
            }
            if (keypad != null)
            {
                keypad.DisplayUpdated += HandleKeypadDisplayUpdated;
                keypad.FeedbackMessage += HandleKeypadFeedback;
            }
            if (cabinetDoor != null)
            {
                cabinetDoor.StatusFeedback += HandleDoorStatusFeedback;
            }
            if (exitDoor != null)
            {
                exitDoor.StatusFeedback += HandleDoorStatusFeedback;
            }
            if (secretNote != null)
            {
                secretNote.NoteInspected += HandleNoteInspected;
            }
            if (playButton != null)
            {
                playButton.onClick.AddListener(OnPlayClicked);
            }
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(OnRestartClicked);
            }
            if (closeNoteButton != null)
            {
                closeNoteButton.onClick.AddListener(CloseNoteOverlay);
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.StateChanged -= HandleGameStateChanged;
                gameManager.VictoryAchieved -= HandleVictoryAchieved;
            }
            if (interactor != null)
            {
                interactor.PromptChanged -= HandlePromptChanged;
            }
            if (inventory != null)
            {
                inventory.ItemAdded -= HandleItemAdded;
            }
            if (keypad != null)
            {
                keypad.DisplayUpdated -= HandleKeypadDisplayUpdated;
                keypad.FeedbackMessage -= HandleKeypadFeedback;
            }
            if (cabinetDoor != null)
            {
                cabinetDoor.StatusFeedback -= HandleDoorStatusFeedback;
            }
            if (exitDoor != null)
            {
                exitDoor.StatusFeedback -= HandleDoorStatusFeedback;
            }
            if (secretNote != null)
            {
                secretNote.NoteInspected -= HandleNoteInspected;
            }
            if (playButton != null)
            {
                playButton.onClick.RemoveListener(OnPlayClicked);
            }
            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(OnRestartClicked);
            }
            if (closeNoteButton != null)
            {
                closeNoteButton.onClick.RemoveListener(CloseNoteOverlay);
            }
        }

        private void Start()
        {
            RefreshInventoryDisplay();
            if (promptText != null) promptText.text = string.Empty;
            if (feedbackText != null) feedbackText.text = string.Empty;
            if (keypadStatusText != null) keypadStatusText.text = "DIGICODE : _ _ _ _";
            if (clueHintText != null) clueHintText.text = "INDICE : Fouillez la pièce pour trouver une petite clé.";
            if (noteOverlayPanel != null) noteOverlayPanel.SetActive(false);
        }

        private void Update()
        {
            if (gameManager != null && gameManager.CurrentState == GameState.Playing && timerText != null)
            {
                timerText.text = $"TEMPS : {FormatTime(gameManager.ElapsedTime)}";
            }

            if (_feedbackClearTimer > 0f)
            {
                _feedbackClearTimer -= Time.deltaTime;
                if (_feedbackClearTimer <= 0f && feedbackText != null)
                {
                    feedbackText.text = string.Empty;
                }
            }

            if (noteOverlayPanel != null && noteOverlayPanel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            {
                CloseNoteOverlay();
            }
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (startPanel != null) startPanel.SetActive(state == GameState.StartMenu);
            if (gameplayPanel != null) gameplayPanel.SetActive(state == GameState.Playing);
            if (victoryPanel != null) victoryPanel.SetActive(state == GameState.Victory);
            if (noteOverlayPanel != null && state != GameState.Playing) noteOverlayPanel.SetActive(false);
        }

        private void HandleVictoryAchieved(float finalTime)
        {
            if (victoryTimeText != null)
            {
                victoryTimeText.text = $"Félicitations ! Vous vous êtes échappé en :\n<b>{FormatTime(finalTime)}</b>";
            }
        }

        private void HandlePromptChanged(string newPrompt)
        {
            if (promptText != null)
            {
                promptText.text = newPrompt;
            }
        }

        private void HandleItemAdded(string itemId, int count)
        {
            RefreshInventoryDisplay();
            string friendlyName = TranslateItemName(itemId);
            ShowTemporaryFeedback($"Objet ajouté : {friendlyName}", new Color(0.35f, 0.95f, 0.55f));

            if (clueHintText != null)
            {
                if (itemId == "SmallKey")
                {
                    clueHintText.text = "INDICE : Utilisez la petite clé sur l'armoire fermée.";
                }
                else if (itemId == "ExitKey")
                {
                    clueHintText.text = "INDICE : Ouvrez la porte principale avec la clé de sortie !";
                }
            }
        }

        private void HandleKeypadDisplayUpdated(string codeDisplay)
        {
            if (keypadStatusText != null)
            {
                keypadStatusText.text = $"DIGICODE : {codeDisplay}";
            }
        }

        private void HandleKeypadFeedback(string message, bool isSuccess)
        {
            Color col = isSuccess ? new Color(0.35f, 0.95f, 0.55f) : new Color(1f, 0.35f, 0.35f);
            ShowTemporaryFeedback(message, col);
        }

        private void HandleDoorStatusFeedback(string message)
        {
            bool isLocked = message.Contains("Verrouillé");
            Color col = isLocked ? new Color(1f, 0.35f, 0.35f) : new Color(0.35f, 0.95f, 0.55f);
            ShowTemporaryFeedback(message, col);
        }

        private void HandleNoteInspected(string title, string body)
        {
            if (noteOverlayPanel == null)
            {
                return;
            }

            bool nextActive = !noteOverlayPanel.activeSelf;
            noteOverlayPanel.SetActive(nextActive);

            if (nextActive)
            {
                if (noteTitleText != null) noteTitleText.text = title;
                if (noteBodyText != null) noteBodyText.text = body;
                if (clueHintText != null)
                {
                    clueHintText.text = "INDICE : Saisissez le code 4 7 2 9 sur le digicode du coffre.";
                }
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        public void CloseNoteOverlay()
        {
            if (noteOverlayPanel != null)
            {
                noteOverlayPanel.SetActive(false);
            }
            if (gameManager != null && gameManager.CurrentState == GameState.Playing)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void RefreshInventoryDisplay()
        {
            if (inventoryText == null || inventory == null)
            {
                return;
            }

            IReadOnlyDictionary<string, int> items = inventory.Items;
            if (items.Count == 0)
            {
                inventoryText.text = "INVENTAIRE : (vide)";
                return;
            }

            StringBuilder sb = new StringBuilder("INVENTAIRE :\n");
            foreach (KeyValuePair<string, int> kvp in items)
            {
                sb.Append($"• {TranslateItemName(kvp.Key)} (x{kvp.Value})\n");
            }
            inventoryText.text = sb.ToString().TrimEnd();
        }

        private void ShowTemporaryFeedback(string message, Color color)
        {
            if (feedbackText != null)
            {
                feedbackText.text = message;
                feedbackText.color = color;
                _feedbackClearTimer = 2.5f;
            }
        }

        private static string TranslateItemName(string itemId)
        {
            switch (itemId)
            {
                case "SmallKey":
                    return "Petite clé";
                case "ExitKey":
                    return "Clé de sortie";
                default:
                    return itemId;
            }
        }

        private static string FormatTime(float seconds)
        {
            int mins = Mathf.FloorToInt(seconds / 60f);
            int secs = Mathf.FloorToInt(seconds % 60f);
            int centis = Mathf.FloorToInt((seconds * 100f) % 100f);
            return $"{mins:00}:{secs:00}.{centis:00}";
        }

        private void OnPlayClicked()
        {
            if (gameManager != null)
            {
                gameManager.StartGame();
            }
        }

        private void OnRestartClicked()
        {
            if (gameManager != null)
            {
                gameManager.RestartGame();
            }
        }

        private void ValidateReferences()
        {
            if (gameManager == null) Debug.LogError($"[HUD] Référence manquante sur '{gameObject.name}' : '{nameof(gameManager)}'.", this);
            if (interactor == null) Debug.LogError($"[HUD] Référence manquante sur '{gameObject.name}' : '{nameof(interactor)}'.", this);
            if (inventory == null) Debug.LogError($"[HUD] Référence manquante sur '{gameObject.name}' : '{nameof(inventory)}'.", this);
            if (startPanel == null) Debug.LogError($"[HUD] Référence manquante sur '{gameObject.name}' : '{nameof(startPanel)}'.", this);
            if (gameplayPanel == null) Debug.LogError($"[HUD] Référence manquante sur '{gameObject.name}' : '{nameof(gameplayPanel)}'.", this);
            if (victoryPanel == null) Debug.LogError($"[HUD] Référence manquante sur '{gameObject.name}' : '{nameof(victoryPanel)}'.", this);
            if (playButton == null) Debug.LogError($"[HUD] Référence manquante sur '{gameObject.name}' : '{nameof(playButton)}'.", this);
            if (restartButton == null) Debug.LogError($"[HUD] Référence manquante sur '{gameObject.name}' : '{nameof(restartButton)}'.", this);
            if (promptText == null) Debug.LogError($"[HUD] Référence manquante sur '{gameObject.name}' : '{nameof(promptText)}'.", this);
            if (inventoryText == null) Debug.LogError($"[HUD] Référence manquante sur '{gameObject.name}' : '{nameof(inventoryText)}'.", this);
            if (timerText == null) Debug.LogError($"[HUD] Référence manquante sur '{gameObject.name}' : '{nameof(timerText)}'.", this);
            if (victoryTimeText == null) Debug.LogError($"[HUD] Référence manquante sur '{gameObject.name}' : '{nameof(victoryTimeText)}'.", this);
        }
    }
}
