using System;
using UnityEngine;

namespace EscapeRoom
{
    [RequireComponent(typeof(Collider))]
    public class ExitTrigger : MonoBehaviour
    {
        private bool _hasTriggered;

        public event Action Reached;

        private void Awake()
        {
            Collider col = GetComponent<Collider>();
            if (col == null)
            {
                Debug.LogError($"[ExitTrigger] Composant manquant sur '{gameObject.name}' : un Collider Trigger est requis.", this);
                return;
            }

            if (!col.isTrigger)
            {
                col.isTrigger = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_hasTriggered)
            {
                return;
            }

            if (other.GetComponent<FPSInput>() != null || other.GetComponentInParent<FPSInput>() != null)
            {
                _hasTriggered = true;
                Reached?.Invoke();
            }
        }
    }
}
