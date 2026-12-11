using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace EscapeRoom.Editor
{
    [InitializeOnLoad]
    public static class EscapeRoomSceneGenerator
    {
        private const string RootObjectName = "--- ESCAPE ROOM SCENE ---";
        private const string ScenePath = "Assets/Scenes/EscapeRoom.unity";

        static EscapeRoomSceneGenerator()
        {
            EditorApplication.delayCall += AutoBuildIfEmpty;
        }

        private static void AutoBuildIfEmpty()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            if (GameObject.Find(RootObjectName) == null && !File.Exists(ScenePath))
            {
                BuildCompleteEscapeRoomScene();
            }
        }

        [MenuItem("ENSAM/Construire ou Reconstruire la Scène Escape Room")]
        public static void BuildCompleteEscapeRoomScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (litShader == null)
            {
                litShader = Shader.Find("Standard");
            }

            Material floorMat = CreateMaterial("Assets/Materials/Mat_Floor.mat", litShader, new Color(0.45f, 0.32f, 0.22f), "Assets/Textures/FloorWood_Albedo.png", 0.0f, 0.35f);
            Material wallMat = CreateMaterial("Assets/Materials/Mat_Wall.mat", litShader, new Color(0.36f, 0.40f, 0.46f), "Assets/Textures/WallPlaster_Albedo.png", 0.0f, 0.2f);
            Material ceilingMat = CreateMaterial("Assets/Materials/Mat_Ceiling.mat", litShader, new Color(0.18f, 0.20f, 0.24f), null, 0.0f, 0.15f);
            Material woodDarkMat = CreateMaterial("Assets/Materials/Mat_WoodFurniture.mat", litShader, new Color(0.28f, 0.17f, 0.10f), "Assets/Textures/FloorWood_Albedo.png", 0.05f, 0.45f);
            Material steelMat = CreateMaterial("Assets/Materials/Mat_SafeSteel.mat", litShader, new Color(0.32f, 0.35f, 0.40f), "Assets/Textures/BrushedSteel_Albedo.png", 0.85f, 0.65f);
            Material goldKeyMat = CreateMaterial("Assets/Materials/Mat_GoldKey.mat", litShader, new Color(0.95f, 0.76f, 0.22f), null, 0.9f, 0.8f);
            Material silverKeyMat = CreateMaterial("Assets/Materials/Mat_SilverKey.mat", litShader, new Color(0.85f, 0.90f, 0.96f), null, 0.95f, 0.85f);
            Material exitDoorMat = CreateMaterial("Assets/Materials/Mat_ExitDoor.mat", litShader, new Color(0.42f, 0.14f, 0.14f), "Assets/Textures/FloorWood_Albedo.png", 0.15f, 0.5f);
            Material keypadBodyMat = CreateMaterial("Assets/Materials/Mat_KeypadBody.mat", litShader, new Color(0.12f, 0.13f, 0.16f), null, 0.6f, 0.7f);
            Material buttonMat = CreateMaterial("Assets/Materials/Mat_KeypadButton.mat", litShader, new Color(0.28f, 0.32f, 0.38f), null, 0.4f, 0.6f);
            Material noteMat = CreateMaterial("Assets/Materials/Mat_SecretNote.mat", litShader, Color.white, "Assets/Textures/SecretNote_Albedo.png", 0.0f, 0.25f);
            Material rugMat = CreateMaterial("Assets/Materials/Mat_Rug.mat", litShader, new Color(0.45f, 0.12f, 0.15f), null, 0.0f, 0.1f);
            Material glassMat = CreateMaterial("Assets/Materials/Mat_LampGlow.mat", litShader, new Color(1.0f, 0.88f, 0.62f), null, 0.0f, 0.9f);
            glassMat.EnableKeyword("_EMISSION");
            glassMat.SetColor("_EmissionColor", new Color(1.0f, 0.82f, 0.48f) * 2.0f);

            AudioClip beepClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/button_beep.wav");
            AudioClip errorClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/code_error.wav");
            AudioClip successClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/code_success.wav");
            AudioClip doorOpenClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/door_open.wav");
            AudioClip doorLockedClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/door_locked.wav");
            AudioClip keyPickupClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/key_pickup.wav");
            AudioClip victoryClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/victory.wav");
            AudioClip ambientClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/ambient_mystery.wav");

            GameObject root = new GameObject(RootObjectName);

            // 1. Architecture de la pièce
            GameObject envGroup = CreateChild(root, "Environment");
            CreateBox(envGroup, "Floor_Main", new Vector3(0f, -0.1f, 0f), new Vector3(8f, 0.2f, 8f), floorMat);
            CreateBox(envGroup, "Floor_ExitCorridor", new Vector3(0f, -0.1f, 5.5f), new Vector3(3f, 0.2f, 3f), floorMat);
            CreateBox(envGroup, "Ceiling_Main", new Vector3(0f, 3.6f, 0f), new Vector3(8f, 0.2f, 8f), ceilingMat);
            CreateBox(envGroup, "Ceiling_ExitCorridor", new Vector3(0f, 3.6f, 5.5f), new Vector3(3f, 0.2f, 3f), ceilingMat);

            CreateBox(envGroup, "Wall_South", new Vector3(0f, 1.75f, -4.1f), new Vector3(8.4f, 3.5f, 0.2f), wallMat);
            CreateBox(envGroup, "Wall_West", new Vector3(-4.1f, 1.75f, 0f), new Vector3(0.2f, 3.5f, 8.4f), wallMat);
            CreateBox(envGroup, "Wall_East", new Vector3(4.1f, 1.75f, 0f), new Vector3(0.2f, 3.5f, 8.4f), wallMat);

            CreateBox(envGroup, "Wall_North_Left", new Vector3(-2.35f, 1.75f, 4.0f), new Vector3(3.5f, 3.5f, 0.2f), wallMat);
            CreateBox(envGroup, "Wall_North_Right", new Vector3(2.35f, 1.75f, 4.0f), new Vector3(3.5f, 3.5f, 0.2f), wallMat);
            CreateBox(envGroup, "Wall_North_Lintel", new Vector3(0f, 2.9f, 4.0f), new Vector3(1.2f, 1.2f, 0.2f), wallMat);

            CreateBox(envGroup, "Corridor_Wall_Left", new Vector3(-1.5f, 1.75f, 5.5f), new Vector3(0.2f, 3.5f, 3.2f), wallMat);
            CreateBox(envGroup, "Corridor_Wall_Right", new Vector3(1.5f, 1.75f, 5.5f), new Vector3(0.2f, 3.5f, 3.2f), wallMat);
            CreateBox(envGroup, "Corridor_Wall_End", new Vector3(0f, 1.75f, 7.0f), new Vector3(3.2f, 3.5f, 0.2f), wallMat);

            CreateBox(envGroup, "Center_Rug", new Vector3(0f, 0.01f, -0.3f), new Vector3(3.6f, 0.02f, 2.6f), rugMat);

            // Bureau & Lampe
            GameObject deskGroup = CreateChild(envGroup, "Detective_Desk");
            CreateBox(deskGroup, "Desk_Top", new Vector3(-3.1f, 0.78f, -1.2f), new Vector3(1.2f, 0.08f, 2.2f), woodDarkMat);
            CreateBox(deskGroup, "Desk_Leg_FL", new Vector3(-2.6f, 0.38f, -0.2f), new Vector3(0.1f, 0.76f, 0.1f), woodDarkMat);
            CreateBox(deskGroup, "Desk_Leg_FR", new Vector3(-2.6f, 0.38f, -2.2f), new Vector3(0.1f, 0.76f, 0.1f), woodDarkMat);
            CreateBox(deskGroup, "Desk_Leg_BL", new Vector3(-3.6f, 0.38f, -0.2f), new Vector3(0.1f, 0.76f, 0.1f), woodDarkMat);
            CreateBox(deskGroup, "Desk_Leg_BR", new Vector3(-3.6f, 0.38f, -2.2f), new Vector3(0.1f, 0.76f, 0.1f), woodDarkMat);
            CreateBox(deskGroup, "DeskLamp_Base", new Vector3(-3.3f, 0.85f, -1.8f), new Vector3(0.22f, 0.06f, 0.22f), steelMat);
            CreateBox(deskGroup, "DeskLamp_Stem", new Vector3(-3.3f, 1.08f, -1.8f), new Vector3(0.05f, 0.42f, 0.05f), steelMat);
            CreateBox(deskGroup, "DeskLamp_Shade", new Vector3(-3.2f, 1.28f, -1.8f), new Vector3(0.28f, 0.14f, 0.28f), glassMat);

            // 2. Éclairage
            GameObject lightingGroup = CreateChild(root, "Lighting");
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.16f, 0.18f, 0.24f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.05f, 0.06f, 0.08f);
            RenderSettings.fogDensity = 0.02f;

            CreatePointLight(lightingGroup, "Light_DeskWarm", new Vector3(-3.15f, 1.22f, -1.8f), new Color(1.0f, 0.78f, 0.45f), 2.5f, 6.5f, LightShadows.Soft);
            CreatePointLight(lightingGroup, "Light_CeilingCenter", new Vector3(0f, 3.25f, 0.5f), new Color(0.68f, 0.78f, 0.98f), 2.0f, 12.0f, LightShadows.Soft);
            CreatePointLight(lightingGroup, "Light_SafeAccent", new Vector3(2.4f, 1.75f, -1.2f), new Color(0.65f, 0.88f, 1.0f), 3.2f, 5.5f, LightShadows.None);
            CreatePointLight(lightingGroup, "Light_ExitCorridor", new Vector3(0f, 2.8f, 5.4f), new Color(0.35f, 1.0f, 0.55f), 2.2f, 6.0f, LightShadows.None);

            // 3. Joueur
            GameObject playerObj = CreateChild(root, "Player");
            playerObj.transform.position = new Vector3(0f, 0f, -2.5f);
            CharacterController cc = playerObj.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);

            FPSInput fpsInput = playerObj.AddComponent<FPSInput>();
            MouseLook mouseLook = playerObj.AddComponent<MouseLook>();
            Inventory inventory = playerObj.AddComponent<Inventory>();
            Interactor interactor = playerObj.AddComponent<Interactor>();

            GameObject cameraObj = CreateChild(playerObj, "PlayerCamera");
            cameraObj.transform.localPosition = new Vector3(0f, 1.62f, 0f);
            Camera cam = cameraObj.AddComponent<Camera>();
            cam.nearClipPlane = 0.08f;
            cam.fieldOfView = 68f;
            cam.backgroundColor = new Color(0.04f, 0.05f, 0.07f);
            cameraObj.AddComponent<AudioListener>();

            SetPrivateField(mouseLook, "cameraTransform", cameraObj.transform);
            SetPrivateField(interactor, "playerCamera", cam);
            SetPrivateField(interactor, "inventory", inventory);

            // 4. Petite clé sur le bureau
            GameObject smallKeyObj = CreateKeyObject(root, "SmallKey", "SmallKey", "Petite clé", new Vector3(-3.05f, 0.86f, -1.55f), goldKeyMat, keyPickupClip);

            // 5. Armoire verrouillée + Note secrète
            GameObject cabinetGroup = CreateChild(root, "Cabinet_Armoire");
            cabinetGroup.transform.position = new Vector3(-3.45f, 0f, 1.8f);
            CreateBox(cabinetGroup, "Cabinet_Back", new Vector3(-0.35f, 1.0f, 0f), new Vector3(0.08f, 2.0f, 1.1f), woodDarkMat);
            CreateBox(cabinetGroup, "Cabinet_Left", new Vector3(0f, 1.0f, -0.52f), new Vector3(0.75f, 2.0f, 0.08f), woodDarkMat);
            CreateBox(cabinetGroup, "Cabinet_Right", new Vector3(0f, 1.0f, 0.52f), new Vector3(0.75f, 2.0f, 0.08f), woodDarkMat);
            CreateBox(cabinetGroup, "Cabinet_Top", new Vector3(0f, 1.98f, 0f), new Vector3(0.78f, 0.08f, 1.12f), woodDarkMat);
            CreateBox(cabinetGroup, "Cabinet_Bottom", new Vector3(0f, 0.06f, 0f), new Vector3(0.78f, 0.12f, 1.12f), woodDarkMat);
            CreateBox(cabinetGroup, "Cabinet_Shelf", new Vector3(0f, 1.15f, 0f), new Vector3(0.68f, 0.05f, 1.0f), woodDarkMat);

            GameObject cabinetHinge = CreateChild(cabinetGroup, "Cabinet_DoorHinge");
            cabinetHinge.transform.localPosition = new Vector3(0.36f, 1.0f, -0.48f);
            GameObject cabinetDoorLeaf = CreateBox(cabinetHinge, "Cabinet_DoorLeaf", new Vector3(0f, 0f, 0.48f), new Vector3(0.06f, 1.84f, 0.96f), woodDarkMat);
            CreateBox(cabinetDoorLeaf, "Cabinet_Handle", new Vector3(0.05f, 0f, 0.36f), new Vector3(0.04f, 0.18f, 0.04f), goldKeyMat);

            AudioSource cabinetAudio = cabinetDoorLeaf.AddComponent<AudioSource>();
            cabinetAudio.playOnAwake = false;
            cabinetAudio.spatialBlend = 1f;

            Door cabinetDoorScript = cabinetDoorLeaf.AddComponent<Door>();
            SetPrivateField(cabinetDoorScript, "doorName", "Armoire");
            SetPrivateField(cabinetDoorScript, "requiredItem", "SmallKey");
            SetPrivateField(cabinetDoorScript, "state", DoorState.Locked);
            SetPrivateField(cabinetDoorScript, "hingeTransform", cabinetHinge.transform);
            SetPrivateField(cabinetDoorScript, "openAngle", -90f);
            SetPrivateField(cabinetDoorScript, "openDuration", 1.0f);
            SetPrivateField(cabinetDoorScript, "playerInventory", inventory);
            SetPrivateField(cabinetDoorScript, "audioSource", cabinetAudio);
            SetPrivateField(cabinetDoorScript, "openSound", doorOpenClip);
            SetPrivateField(cabinetDoorScript, "lockedSound", doorLockedClip);

            GameObject noteObj = CreateBox(cabinetGroup, "SecretNote", new Vector3(-0.02f, 1.20f, 0f), new Vector3(0.28f, 0.015f, 0.34f), noteMat);
            noteObj.transform.localRotation = Quaternion.Euler(0f, 78f, 0f);
            SecretNote secretNoteScript = noteObj.AddComponent<SecretNote>();

            // 6. Coffre-fort & Digicode (Safe_And_Keypad)
            // Positionné contre le mur Est (x = 3.35), tourné de -90° autour de Y :
            // -> Local +Z pointe vers -X (directement face au centre de la pièce et au joueur !)
            // -> Local +X pointe vers +Z (gauche vue du joueur), Local -X pointe vers -Z (droite vue du joueur)
            GameObject safeStation = CreateChild(root, "Safe_And_Keypad");
            safeStation.transform.position = new Vector3(3.35f, 0f, -1.2f);
            safeStation.transform.rotation = Quaternion.Euler(0f, -90f, 0f);

            CreateBox(safeStation, "Safe_Pedestal", new Vector3(0f, 0.42f, 0f), new Vector3(1.15f, 0.84f, 0.90f), woodDarkMat);

            // Coffre-fort à droite (local X = -0.22)
            GameObject chestObj = CreateChild(safeStation, "Chest_Safe");
            chestObj.transform.localPosition = new Vector3(-0.22f, 0.84f, 0f);
            CreateBox(chestObj, "Chest_Bottom", new Vector3(0f, 0.03f, 0f), new Vector3(0.56f, 0.06f, 0.48f), steelMat);
            CreateBox(chestObj, "Chest_Front", new Vector3(0f, 0.16f, 0.22f), new Vector3(0.56f, 0.24f, 0.04f), steelMat);
            CreateBox(chestObj, "Chest_Back", new Vector3(0f, 0.16f, -0.22f), new Vector3(0.56f, 0.24f, 0.04f), steelMat);
            CreateBox(chestObj, "Chest_Left", new Vector3(-0.26f, 0.16f, 0f), new Vector3(0.04f, 0.24f, 0.48f), steelMat);
            CreateBox(chestObj, "Chest_Right", new Vector3(0.26f, 0.16f, 0f), new Vector3(0.04f, 0.24f, 0.48f), steelMat);

            // Charnière arrière du coffre (local Z = -0.22)
            GameObject lidHinge = CreateChild(chestObj, "Chest_LidHinge");
            lidHinge.transform.localPosition = new Vector3(0f, 0.28f, -0.22f);
            CreateBox(lidHinge, "Chest_Lid", new Vector3(0f, 0.03f, 0.22f), new Vector3(0.58f, 0.06f, 0.50f), steelMat);

            GameObject exitKeyObj = CreateKeyObject(chestObj, "ExitKey", "ExitKey", "Clé de sortie", Vector3.zero, silverKeyMat, keyPickupClip);
            exitKeyObj.transform.localPosition = new Vector3(0f, 0.11f, 0f);
            Collider exitKeyCol = exitKeyObj.GetComponent<Collider>();

            AudioSource chestAudio = chestObj.AddComponent<AudioSource>();
            chestAudio.playOnAwake = false;
            chestAudio.spatialBlend = 1f;

            Chest chestScript = chestObj.AddComponent<Chest>();
            SetPrivateField(chestScript, "lidHinge", lidHinge.transform);
            SetPrivateField(chestScript, "exitKeyCollider", exitKeyCol);
            SetPrivateField(chestScript, "audioSource", chestAudio);
            SetPrivateField(chestScript, "openSound", doorOpenClip);
            SetPrivateField(chestScript, "openAngle", -95f);
            SetPrivateField(chestScript, "openDuration", 1.0f);

            // Digicode à gauche du coffre (local X = +0.32), parent avec Scale = (1, 1, 1) !
            // La face avant (+Z) est incliné légèrement vers le haut (-15° autour de X) face au joueur
            GameObject keypadObj = CreateChild(safeStation, "Keypad_Unit");
            keypadObj.transform.localPosition = new Vector3(0.32f, 1.11f, 0.05f);
            keypadObj.transform.localRotation = Quaternion.Euler(-15f, 0f, 0f);
            keypadObj.transform.localScale = Vector3.one;

            // Boîtier noir du digicode (épaisseur 0.06 -> face avant à Z = +0.03)
            CreateBox(keypadObj, "Keypad_Chassis", Vector3.zero, new Vector3(0.38f, 0.54f, 0.06f), keypadBodyMat);

            AudioSource keypadAudio = keypadObj.AddComponent<AudioSource>();
            keypadAudio.playOnAwake = false;
            keypadAudio.spatialBlend = 1f;

            // Écran LED 3D sur la face avant (+Z = 0.035), orienté à 180° en Y pour que TextMeshPro regarde vers +Z (le joueur)
            GameObject displayObj = CreateChild(keypadObj, "Keypad_Display3D");
            displayObj.transform.localPosition = new Vector3(0f, 0.19f, 0.035f);
            displayObj.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMeshPro displayTmp = displayObj.AddComponent<TextMeshPro>();
            displayTmp.text = "_ _ _ _";
            displayTmp.fontSize = 0.58f;
            displayTmp.alignment = TextAlignmentOptions.Center;
            displayTmp.color = Color.cyan;
            displayObj.GetComponent<RectTransform>().sizeDelta = new Vector2(0.34f, 0.08f);

            Keypad keypadScript = keypadObj.AddComponent<Keypad>();
            SetPrivateField(keypadScript, "secretCode", new List<int> { 4, 7, 2, 9 });
            SetPrivateField(keypadScript, "worldDisplayText", displayTmp);
            SetPrivateField(keypadScript, "audioSource", keypadAudio);
            SetPrivateField(keypadScript, "beepSound", beepClip);
            SetPrivateField(keypadScript, "errorSound", errorClip);
            SetPrivateField(keypadScript, "successSound", successClip);

            SetPrivateField(chestScript, "keypad", keypadScript);

            // 10 boutons individuels en relief sur la face avant (+Z = 0.044)
            int[] layoutDigits = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
            for (int i = 0; i < layoutDigits.Length; i++)
            {
                int digit = layoutDigits[i];
                int row = i / 3;
                int col = (i < 9) ? (i % 3) : 1;

                // col=0 est à gauche du joueur (+X local), col=2 à droite (-X local)
                float xPos = (1 - col) * 0.105f;
                float yPos = 0.075f - row * 0.088f;

                GameObject btnObj = CreateBox(keypadObj, $"KeypadButton_{digit}", new Vector3(xPos, yPos, 0.044f), new Vector3(0.08f, 0.068f, 0.028f), buttonMat);
                KeypadButton btnScript = btnObj.AddComponent<KeypadButton>();
                SetPrivateField(btnScript, "digit", digit);
                SetPrivateField(btnScript, "keypad", keypadScript);

                // Étiquette chiffrée sur la face avant du bouton (en espace local du bouton, Z = +0.55 dépasse la face avant +0.50)
                GameObject labelObj = CreateChild(btnObj, $"Label_{digit}");
                labelObj.transform.localPosition = new Vector3(0f, 0f, 0.56f);
                labelObj.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                labelObj.transform.localScale = new Vector3(1f / 0.08f, 1f / 0.068f, 1f);
                TextMeshPro btnTmp = labelObj.AddComponent<TextMeshPro>();
                btnTmp.text = digit.ToString();
                btnTmp.fontSize = 0.45f;
                btnTmp.fontStyle = FontStyles.Bold;
                btnTmp.alignment = TextAlignmentOptions.Center;
                btnTmp.color = Color.white;
                labelObj.GetComponent<RectTransform>().sizeDelta = new Vector2(0.075f, 0.065f);
            }

            // 7. Porte de sortie
            GameObject exitDoorGroup = CreateChild(root, "ExitDoor_Assembly");
            exitDoorGroup.transform.position = new Vector3(0f, 0f, 4.0f);

            GameObject exitHinge = CreateChild(exitDoorGroup, "ExitDoor_Hinge");
            exitHinge.transform.localPosition = new Vector3(-0.58f, 1.15f, 0f);

            GameObject exitDoorLeaf = CreateBox(exitHinge, "ExitDoor_Leaf", new Vector3(0.58f, 0f, 0f), new Vector3(1.16f, 2.28f, 0.10f), exitDoorMat);
            CreateBox(exitDoorLeaf, "ExitDoor_Handle", new Vector3(0.45f, -0.1f, -0.07f), new Vector3(0.06f, 0.22f, 0.06f), silverKeyMat);

            AudioSource exitDoorAudio = exitDoorLeaf.AddComponent<AudioSource>();
            exitDoorAudio.playOnAwake = false;
            exitDoorAudio.spatialBlend = 1f;

            Door exitDoorScript = exitDoorLeaf.AddComponent<Door>();
            SetPrivateField(exitDoorScript, "doorName", "Porte de sortie");
            SetPrivateField(exitDoorScript, "requiredItem", "ExitKey");
            SetPrivateField(exitDoorScript, "state", DoorState.Locked);
            SetPrivateField(exitDoorScript, "hingeTransform", exitHinge.transform);
            SetPrivateField(exitDoorScript, "openAngle", 90f);
            SetPrivateField(exitDoorScript, "openDuration", 1.0f);
            SetPrivateField(exitDoorScript, "playerInventory", inventory);
            SetPrivateField(exitDoorScript, "audioSource", exitDoorAudio);
            SetPrivateField(exitDoorScript, "openSound", doorOpenClip);
            SetPrivateField(exitDoorScript, "lockedSound", doorLockedClip);

            GameObject exitTriggerObj = CreateChild(root, "ExitTriggerZone");
            exitTriggerObj.transform.position = new Vector3(0f, 1.2f, 5.4f);
            BoxCollider triggerCol = exitTriggerObj.AddComponent<BoxCollider>();
            triggerCol.size = new Vector3(2.4f, 2.4f, 1.8f);
            triggerCol.isTrigger = true;
            ExitTrigger exitTriggerScript = exitTriggerObj.AddComponent<ExitTrigger>();

            // 8. Managers & HUD
            GameObject managersGroup = CreateChild(root, "Managers");
            GameManager gameManager = managersGroup.AddComponent<GameManager>();
            managersGroup.AddComponent<FrameRateDebug>();

            AudioSource ambientSource = managersGroup.AddComponent<AudioSource>();
            ambientSource.clip = ambientClip;
            ambientSource.loop = true;
            ambientSource.volume = 0.22f;
            ambientSource.playOnAwake = true;

            AudioSource globalSfxSource = managersGroup.AddComponent<AudioSource>();
            globalSfxSource.playOnAwake = false;

            AudioManager audioManager = managersGroup.AddComponent<AudioManager>();
            SetPrivateField(audioManager, "gameManager", gameManager);
            SetPrivateField(audioManager, "ambientSource", ambientSource);
            SetPrivateField(audioManager, "sfxSource", globalSfxSource);
            SetPrivateField(audioManager, "victoryFanfare", victoryClip);

            HUD hudScript = BuildCompleteHUD(root, gameManager, interactor, inventory, keypadScript, cabinetDoorScript, exitDoorScript, secretNoteScript);

            SetPrivateField(gameManager, "exitTrigger", exitTriggerScript);
            SetPrivateField(gameManager, "playerInput", fpsInput);
            SetPrivateField(gameManager, "mouseLook", mouseLook);
            SetPrivateField(gameManager, "interactor", interactor);
            SetPrivateField(gameManager, "hud", hudScript);

            SavePrefab(smallKeyObj, "Assets/Prefabs/SmallKey.prefab");
            SavePrefab(exitKeyObj, "Assets/Prefabs/ExitKey.prefab");

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ENSAM EscapeRoom] Scène 3D complète générée avec succès !");
        }

        private static HUD BuildCompleteHUD(
            GameObject root,
            GameManager gameManager,
            Interactor interactor,
            Inventory inventory,
            Keypad keypad,
            Door cabinetDoor,
            Door exitDoor,
            SecretNote secretNote)
        {
            GameObject eventSystemObj = CreateChild(root, "EventSystem");
            eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<StandaloneInputModule>();

            GameObject canvasObj = CreateChild(root, "HUD_Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasObj.AddComponent<GraphicRaycaster>();

            HUD hud = canvasObj.AddComponent<HUD>();

            GameObject gameplayPanel = CreateUIPanel(canvasObj, "GameplayPanel", new Color(0f, 0f, 0f, 0f));

            GameObject crosshairObj = new GameObject("Crosshair");
            crosshairObj.transform.SetParent(gameplayPanel.transform, false);
            Image crosshairImg = crosshairObj.AddComponent<Image>();
            crosshairImg.color = new Color(1f, 1f, 1f, 0.85f);
            RectTransform chRect = crosshairObj.GetComponent<RectTransform>();
            chRect.anchorMin = new Vector2(0.5f, 0.5f);
            chRect.anchorMax = new Vector2(0.5f, 0.5f);
            chRect.sizeDelta = new Vector2(8f, 8f);

            TextMeshProUGUI promptText = CreateUIText(gameplayPanel, "PromptText", "", 28, TextAlignmentOptions.Center, new Vector2(0.5f, 0.42f), new Vector2(760f, 56f), Color.white);
            promptText.fontStyle = FontStyles.Bold;

            TextMeshProUGUI feedbackText = CreateUIText(gameplayPanel, "FeedbackText", "", 26, TextAlignmentOptions.Center, new Vector2(0.5f, 0.35f), new Vector2(820f, 50f), Color.green);

            GameObject timerBox = CreateAnchoredBox(gameplayPanel, "TimerBox", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-180f, -55f), new Vector2(300f, 64f), new Color(0.06f, 0.08f, 0.12f, 0.78f));
            TextMeshProUGUI timerText = CreateUIText(timerBox, "TimerText", "TEMPS : 00:00.00", 24, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(280f, 50f), new Color(0.55f, 0.88f, 1f));

            GameObject invBox = CreateAnchoredBox(gameplayPanel, "InventoryBox", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(210f, -95f), new Vector2(360f, 140f), new Color(0.06f, 0.08f, 0.12f, 0.78f));
            TextMeshProUGUI inventoryText = CreateUIText(invBox, "InventoryText", "INVENTAIRE : (vide)", 22, TextAlignmentOptions.TopLeft, new Vector2(0.5f, 0.5f), new Vector2(320f, 110f), Color.white);

            GameObject keypadBox = CreateAnchoredBox(gameplayPanel, "KeypadStatusBox", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-180f, -130f), new Vector2(300f, 58f), new Color(0.06f, 0.08f, 0.12f, 0.78f));
            TextMeshProUGUI keypadStatusText = CreateUIText(keypadBox, "KeypadStatusText", "DIGICODE : _ _ _ _", 22, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(280f, 44f), Color.cyan);

            GameObject clueBox = CreateAnchoredBox(gameplayPanel, "ClueBox", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(360f, 55f), new Vector2(660f, 64f), new Color(0.06f, 0.08f, 0.12f, 0.78f));
            TextMeshProUGUI clueHintText = CreateUIText(clueBox, "ClueHintText", "INDICE : Fouillez la pièce pour trouver une petite clé.", 20, TextAlignmentOptions.MidlineLeft, new Vector2(0.5f, 0.5f), new Vector2(620f, 50f), new Color(1f, 0.88f, 0.55f));

            GameObject noteOverlayPanel = CreateUIPanel(canvasObj, "NoteOverlayPanel", new Color(0f, 0f, 0f, 0.75f));
            GameObject paperCard = CreateAnchoredBox(noteOverlayPanel, "NotePaperCard", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(680f, 520f), new Color(0.92f, 0.86f, 0.72f, 1f));
            TextMeshProUGUI noteTitleText = CreateUIText(paperCard, "NoteTitleText", "NOTE CONFIDENTIELLE", 32, TextAlignmentOptions.Center, new Vector2(0.5f, 0.85f), new Vector2(600f, 56f), new Color(0.22f, 0.12f, 0.06f));
            noteTitleText.fontStyle = FontStyles.Bold;
            TextMeshProUGUI noteBodyText = CreateUIText(paperCard, "NoteBodyText", "", 24, TextAlignmentOptions.Center, new Vector2(0.5f, 0.50f), new Vector2(580f, 260f), new Color(0.18f, 0.12f, 0.08f));
            Button closeNoteButton = CreateUIButton(paperCard, "CloseNoteButton", "FERMER [E / ÉCHAP]", new Vector2(0.5f, 0.14f), new Vector2(280f, 54f), new Color(0.22f, 0.15f, 0.10f));
            noteOverlayPanel.SetActive(false);

            GameObject startPanel = CreateUIPanel(canvasObj, "StartPanel", new Color(0.04f, 0.05f, 0.08f, 0.94f));
            TextMeshProUGUI titleText = CreateUIText(startPanel, "TitleText", "ESCAPE ROOM", 76, TextAlignmentOptions.Center, new Vector2(0.5f, 0.74f), new Vector2(1100f, 110f), new Color(0.95f, 0.80f, 0.42f));
            titleText.fontStyle = FontStyles.Bold;

            TextMeshProUGUI subtitleText = CreateUIText(startPanel, "SubtitleText", "ENSAM Casablanca — Master TI & IDMS — Projet C# & Unity 6", 24, TextAlignmentOptions.Center, new Vector2(0.5f, 0.64f), new Vector2(1000f, 44f), new Color(0.65f, 0.78f, 0.92f));

            string story = "Vous vous réveillez enfermé dans une pièce mystérieuse.\n" +
                           "Inspectez les lieux, trouvez la petite clé cachée pour ouvrir l'armoire,\n" +
                           "découvrez le code secret du coffre-fort et récupérez la clé de sortie.\n\n" +
                           "Commandes : [ZQSD / WASD] Déplacer  •  [Souris] Regarder  •  [E] Interagir  •  [R] Recommencer";
            CreateUIText(startPanel, "StorySummaryText", story, 24, TextAlignmentOptions.Center, new Vector2(0.5f, 0.45f), new Vector2(1150f, 240f), Color.white);

            Button playButton = CreateUIButton(startPanel, "PlayButton", "PLAY", new Vector2(0.5f, 0.22f), new Vector2(300f, 74f), new Color(0.16f, 0.56f, 0.36f));

            GameObject victoryPanel = CreateUIPanel(canvasObj, "VictoryPanel", new Color(0.03f, 0.07f, 0.06f, 0.94f));
            TextMeshProUGUI vicHeader = CreateUIText(victoryPanel, "VictoryTitleText", "ÉVASION RÉUSSIE !", 72, TextAlignmentOptions.Center, new Vector2(0.5f, 0.72f), new Vector2(1100f, 100f), new Color(0.35f, 0.96f, 0.58f));
            vicHeader.fontStyle = FontStyles.Bold;

            TextMeshProUGUI victoryTimeText = CreateUIText(victoryPanel, "VictoryTimeText", "Temps total : 00:00.00", 34, TextAlignmentOptions.Center, new Vector2(0.5f, 0.50f), new Vector2(950f, 140f), Color.white);
            CreateUIText(victoryPanel, "RestartHintText", "Appuyez sur R ou cliquez sur RESTART pour rejouer", 22, TextAlignmentOptions.Center, new Vector2(0.5f, 0.35f), new Vector2(850f, 44f), new Color(0.75f, 0.85f, 0.80f));
            Button restartButton = CreateUIButton(victoryPanel, "RestartButton", "RESTART", new Vector2(0.5f, 0.22f), new Vector2(300f, 74f), new Color(0.18f, 0.48f, 0.72f));
            victoryPanel.SetActive(false);

            SetPrivateField(hud, "gameManager", gameManager);
            SetPrivateField(hud, "interactor", interactor);
            SetPrivateField(hud, "inventory", inventory);
            SetPrivateField(hud, "keypad", keypad);
            SetPrivateField(hud, "cabinetDoor", cabinetDoor);
            SetPrivateField(hud, "exitDoor", exitDoor);
            SetPrivateField(hud, "secretNote", secretNote);

            SetPrivateField(hud, "startPanel", startPanel);
            SetPrivateField(hud, "gameplayPanel", gameplayPanel);
            SetPrivateField(hud, "victoryPanel", victoryPanel);
            SetPrivateField(hud, "noteOverlayPanel", noteOverlayPanel);

            SetPrivateField(hud, "playButton", playButton);
            SetPrivateField(hud, "restartButton", restartButton);
            SetPrivateField(hud, "closeNoteButton", closeNoteButton);

            SetPrivateField(hud, "promptText", promptText);
            SetPrivateField(hud, "feedbackText", feedbackText);
            SetPrivateField(hud, "inventoryText", inventoryText);
            SetPrivateField(hud, "clueHintText", clueHintText);
            SetPrivateField(hud, "keypadStatusText", keypadStatusText);
            SetPrivateField(hud, "timerText", timerText);
            SetPrivateField(hud, "victoryTimeText", victoryTimeText);
            SetPrivateField(hud, "noteTitleText", noteTitleText);
            SetPrivateField(hud, "noteBodyText", noteBodyText);

            return hud;
        }

        private static GameObject CreateKeyObject(GameObject parent, string objName, string itemId, string displayName, Vector3 pos, Material mat, AudioClip clip)
        {
            GameObject keyRoot = CreateChild(parent, objName);
            keyRoot.transform.position = pos;

            GameObject bow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bow.name = "Key_Bow";
            bow.transform.SetParent(keyRoot.transform, false);
            bow.transform.localScale = new Vector3(0.08f, 0.01f, 0.08f);
            bow.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(bow.GetComponent<Collider>());

            GameObject shaft = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shaft.name = "Key_Shaft";
            shaft.transform.SetParent(keyRoot.transform, false);
            shaft.transform.localPosition = new Vector3(0.08f, 0f, 0f);
            shaft.transform.localScale = new Vector3(0.11f, 0.014f, 0.02f);
            shaft.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(shaft.GetComponent<Collider>());

            GameObject teeth = GameObject.CreatePrimitive(PrimitiveType.Cube);
            teeth.name = "Key_Teeth";
            teeth.transform.SetParent(keyRoot.transform, false);
            teeth.transform.localPosition = new Vector3(0.11f, 0f, -0.02f);
            teeth.transform.localScale = new Vector3(0.035f, 0.014f, 0.03f);
            teeth.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(teeth.GetComponent<Collider>());

            BoxCollider col = keyRoot.AddComponent<BoxCollider>();
            col.center = new Vector3(0.05f, 0f, 0f);
            col.size = new Vector3(0.24f, 0.08f, 0.16f);

            KeyPickup pickup = keyRoot.AddComponent<KeyPickup>();
            SetPrivateField(pickup, "itemId", itemId);
            SetPrivateField(pickup, "displayName", displayName);
            SetPrivateField(pickup, "pickupSound", clip);

            return keyRoot;
        }

        private static Material CreateMaterial(string path, Shader shader, Color color, string texturePath, float metallic, float smoothness)
        {
            Material mat = new Material(shader);
            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (!string.IsNullOrEmpty(texturePath))
            {
                Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
                if (tex != null)
                {
                    mat.mainTexture = tex;
                    if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
                }
            }
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static GameObject CreateChild(GameObject parent, string name)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            return go;
        }

        private static GameObject CreateBox(GameObject parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent.transform, false);
            box.transform.localPosition = localPos;
            box.transform.localScale = localScale;
            if (mat != null) box.GetComponent<Renderer>().sharedMaterial = mat;
            return box;
        }

        private static void CreatePointLight(GameObject parent, string name, Vector3 pos, Color color, float intensity, float range, LightShadows shadows)
        {
            GameObject lightObj = CreateChild(parent, name);
            lightObj.transform.position = pos;
            Light l = lightObj.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = shadows;
        }

        private static GameObject CreateUIPanel(GameObject parent, string name, Color bgColor)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent.transform, false);
            Image img = panel.AddComponent<Image>();
            img.color = bgColor;
            img.raycastTarget = bgColor.a > 0.05f;
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return panel;
        }

        private static GameObject CreateAnchoredBox(GameObject parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta, Color bgColor)
        {
            GameObject box = new GameObject(name);
            box.transform.SetParent(parent.transform, false);
            Image img = box.AddComponent<Image>();
            img.color = bgColor;
            RectTransform rect = box.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = sizeDelta;
            return box;
        }

        private static TextMeshProUGUI CreateUIText(GameObject parent, string name, string text, float fontSize, TextAlignmentOptions alignment, Vector2 anchor, Vector2 size, Color color)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent.transform, false);
            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = color;
            tmp.raycastTarget = false;
            RectTransform rect = textObj.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
            return tmp;
        }

        private static Button CreateUIButton(GameObject parent, string name, string label, Vector2 anchor, Vector2 size, Color bgColor)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent.transform, false);
            Image img = btnObj.AddComponent<Image>();
            img.color = bgColor;
            Button btn = btnObj.AddComponent<Button>();
            RectTransform rect = btnObj.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;

            TextMeshProUGUI labelTmp = CreateUIText(btnObj, "Label", label, 28, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), size, Color.white);
            labelTmp.fontStyle = FontStyles.Bold;
            return btn;
        }

        private static void SavePrefab(GameObject target, string prefabPath)
        {
            PrefabUtility.SaveAsPrefabAssetAndConnect(target, prefabPath, InteractionMode.AutomatedAction);
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            SerializedObject so = new SerializedObject((Object)target);
            SerializedProperty prop = so.FindProperty(fieldName);
            if (prop != null)
            {
                if (value is Object unityObj) prop.objectReferenceValue = unityObj;
                else if (value is string strVal) prop.stringValue = strVal;
                else if (value is float floatVal) prop.floatValue = floatVal;
                else if (value is System.Enum enumVal) prop.enumValueIndex = System.Convert.ToInt32(enumVal);
                else if (value is List<int> intList)
                {
                    prop.arraySize = intList.Count;
                    for (int i = 0; i < intList.Count; i++)
                    {
                        prop.GetArrayElementAtIndex(i).intValue = intList[i];
                    }
                }
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}
