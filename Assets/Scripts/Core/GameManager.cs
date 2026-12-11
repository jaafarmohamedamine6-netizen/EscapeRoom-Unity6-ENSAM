using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EscapeRoom
{
    public enum GameState
    {
        StartMenu,
        Playing,
        Victory
    }

    public class GameManager : MonoBehaviour
    {
        [Header("Références de scène")]
        [SerializeField] private ExitTrigger exitTrigger;
        [SerializeField] private FPSInput playerInput;
        [SerializeField] private MouseLook mouseLook;
        [SerializeField] private Interactor interactor;
        [SerializeField] private HUD hud;

        public GameState CurrentState { get; private set; } = GameState.StartMenu;
        public float ElapsedTime { get; private set; }

        public event Action<GameState> StateChanged;
        public event Action<float> VictoryAchieved;

        private void Awake()
        {
            ValidateReferences();
            ElapsedTime = 0f;
            CurrentState = GameState.StartMenu;
        }

        private void OnEnable()
        {
            if (exitTrigger != null)
            {
                exitTrigger.Reached += HandleExitReached;
            }
        }

        private void OnDisable()
        {
            if (exitTrigger != null)
            {
                exitTrigger.Reached -= HandleExitReached;
            }
        }

        private void Start()
        {
            ApplyStatePermissions(GameState.StartMenu);
            StateChanged?.Invoke(CurrentState);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartGame();
                return;
            }

            if (CurrentState == GameState.Playing)
            {
                ElapsedTime += Time.deltaTime;
            }
        }

        public void StartGame()
        {
            if (CurrentState != GameState.StartMenu)
            {
                return;
            }

            ElapsedTime = 0f;
            CurrentState = GameState.Playing;
            ApplyStatePermissions(CurrentState);
            StateChanged?.Invoke(CurrentState);
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.buildIndex);
        }

        private void HandleExitReached()
        {
            if (CurrentState != GameState.Playing)
            {
                return;
            }

            CurrentState = GameState.Victory;
            ApplyStatePermissions(CurrentState);
            StateChanged?.Invoke(CurrentState);
            VictoryAchieved?.Invoke(ElapsedTime);
        }

        private void ApplyStatePermissions(GameState state)
        {
            bool isPlaying = state == GameState.Playing;

            if (playerInput != null)
            {
                playerInput.enabled = isPlaying;
            }

            if (mouseLook != null)
            {
                mouseLook.SetLookEnabled(isPlaying);
            }

            if (interactor != null)
            {
                interactor.enabled = isPlaying;
            }

            Cursor.lockState = isPlaying ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !isPlaying;
        }

        private void ValidateReferences()
        {
            if (exitTrigger == null)
                Debug.LogError($"[GameManager] Référence manquante sur '{gameObject.name}' : le champ '{nameof(exitTrigger)}' n'est pas assigné dans l'Inspector.", this);
            if (playerInput == null)
                Debug.LogError($"[GameManager] Référence manquante sur '{gameObject.name}' : le champ '{nameof(playerInput)}' n'est pas assigné dans l'Inspector.", this);
            if (mouseLook == null)
                Debug.LogError($"[GameManager] Référence manquante sur '{gameObject.name}' : le champ '{nameof(mouseLook)}' n'est pas assigné dans l'Inspector.", this);
            if (interactor == null)
                Debug.LogError($"[GameManager] Référence manquante sur '{gameObject.name}' : le champ '{nameof(interactor)}' n'est pas assigné dans l'Inspector.", this);
            if (hud == null)
                Debug.LogError($"[GameManager] Référence manquante sur '{gameObject.name}' : le champ '{nameof(hud)}' n'est pas assigné dans l'Inspector.", this);
        }
    }
}
