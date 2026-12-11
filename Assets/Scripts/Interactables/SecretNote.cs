using System;
using UnityEngine;

namespace EscapeRoom
{
    public class SecretNote : MonoBehaviour, IInteractable
    {
        [Header("Contenu de l'indice")]
        [SerializeField] private string noteTitle = "NOTE CONFIDENTIELLE";
        [TextArea(3, 6)]
        [SerializeField] private string noteContent = "Rapport d'enquête — Cellule 04 :\n\nLe coffre-fort de sécurité a été programmé avec le code :\n\n4 - 7 - 2 - 9\n\nGardez cette note enfermée dans l'armoire.";

        public event Action<string, string> NoteInspected;

        public string Prompt => "Appuyez sur E pour lire la note";

        public void Interact(Interactor who)
        {
            NoteInspected?.Invoke(noteTitle, noteContent);
        }
    }
}
