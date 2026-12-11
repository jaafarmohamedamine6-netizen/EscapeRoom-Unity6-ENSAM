# Escape Room 3D — Projet Unity 6 (ENSAM Casablanca)
**Réalisé par :** JAAFAR Mohamed Amine & CHAHIL Mohamed <br>

Jeu d'évasion 3D à la première personne développé sous **Unity 6 (`6000.3.27f1`)** et **C# 9**.  
**Scène principale :** `Assets/Scenes/EscapeRoom.unity`

---

## 1. Commandes (Controls)

| Touche / Action | Effet |
| :--- | :--- |
| **`Z Q S D`** / **`W A S D`** / **Flèches** | Déplacer le joueur |
| **Souris** | Orienter la caméra (regarder autour de soi) |
| **`E`** | Interagir (ramasser une clé, ouvrir une porte, lire la note, saisir un chiffre) |
| **`E`** ou **`Échap`** | Fermer la note confidentielle |
| **`R`** | Recommencer la partie instantanément |
| **`F1` / `F2` / `F3`** | Tester la fluidité à `30 FPS`, `144 FPS` ou illimité |

---

## 2. Comment jouer (How to Play)

1. **Démarrer :** Cliquez sur le bouton **`PLAY`** sur l'écran d'accueil pour lancer le chronomètre.
2. **Trouver la première clé :** Approchez-vous du bureau et appuyez sur **`E`** pour ramasser la **Petite clé** (`SmallKey`).
3. **Ouvrir l'armoire :** Dirigez-vous vers l'armoire verrouillée à gauche, visez la porte et appuyez sur **`E`** pour la déverrouiller.
4. **Découvrir le code :** Lisez la **Note confidentielle** (`E`) sur l'étagère pour obtenir la combinaison secrète (`4 - 7 - 2 - 9`).
5. **Déverrouiller le coffre-fort :** Devant le digicode, pointez le viseur blanc successivement sur les touches **`4`**, **`7`**, **`2`**, **`9`** et appuyez sur **`E`** sur chaque chiffre.
6. **Récupérer la clé finale :** Une fois le couvercle du coffre ouvert, ramassez la **Clé de sortie** (`ExitKey`) avec **`E`**.
7. **S'échapper :** Ouvrez la porte principale au fond de la pièce avec **`E`** et franchissez le couloir pour afficher l'écran de victoire et votre temps final.

---

## 3. Bugs connus & Remarques techniques (Known Bugs)

* **Aucun bug bloquant** n'est recensé sur la scène finale (`Assets/Scenes/EscapeRoom.unity`) sous Unity `6000.3.27f1`.
* **Curseur verrouillé dans l'éditeur :** Pendant le mode jeu (`Play`), le curseur de la souris est volontairement masqué et verrouillé au centre pour la caméra FPS. Appuyez sur **`Échap`** pour libérer le curseur et accéder à l'interface de l'éditeur Unity.
* **Reconstruction de scène :** Si la scène est régénérée via le menu `ENSAM > Construire ou Reconstruire la Scène Escape Room`, il est recommandé d'utiliser directement la scène déjà sauvegardée (`EscapeRoom.unity`) où tous les boutons du digicode sont calibrés.
