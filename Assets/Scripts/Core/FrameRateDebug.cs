using UnityEngine;

namespace EscapeRoom
{
    public class FrameRateDebug : MonoBehaviour
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F1))
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = 30;
                Debug.Log("[FrameRateDebug] Cadence fixée à 30 FPS.");
            }
            else if (Input.GetKeyDown(KeyCode.F2))
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = 144;
                Debug.Log("[FrameRateDebug] Cadence fixée à 144 FPS.");
            }
            else if (Input.GetKeyDown(KeyCode.F3))
            {
                Application.targetFrameRate = -1;
                Debug.Log("[FrameRateDebug] Cadence illimitée.");
            }
        }
    }
}
