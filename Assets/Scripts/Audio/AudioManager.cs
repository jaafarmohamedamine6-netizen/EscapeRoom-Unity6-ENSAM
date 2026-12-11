using UnityEngine;

namespace EscapeRoom
{
    public class AudioManager : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private AudioSource ambientSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip victoryFanfare;

        private void Awake()
        {
            if (gameManager == null)
                Debug.LogError($"[AudioManager] Référence manquante sur '{gameObject.name}' : le champ '{nameof(gameManager)}' n'est pas assigné dans l'Inspector.", this);
            if (ambientSource == null)
                Debug.LogError($"[AudioManager] Référence manquante sur '{gameObject.name}' : le champ '{nameof(ambientSource)}' n'est pas assigné dans l'Inspector.", this);
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.VictoryAchieved += HandleVictory;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.VictoryAchieved -= HandleVictory;
            }
        }

        private void HandleVictory(float totalSeconds)
        {
            if (ambientSource != null && ambientSource.isPlaying)
            {
                ambientSource.Stop();
            }

            if (sfxSource != null && victoryFanfare != null)
            {
                sfxSource.PlayOneShot(victoryFanfare);
            }
        }
    }
}
