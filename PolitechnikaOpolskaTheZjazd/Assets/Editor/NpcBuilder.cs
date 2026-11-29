using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace TheZjazd.Dialogue.EditorTools
{
    /// <summary>
    /// Creates the dialogue box and NPC prefabs (only when missing, so visual edits in them are kept)
    /// and builds NpcTestScene. Also used by ExamSupervisorSceneBuilder to add the dialogue and the lecturer.
    /// </summary>
    public static class NpcBuilder
    {
        public const string DialogueBoxPrefabPath = "Assets/Prefabs/DialogueBox.prefab";
        public const string TalkerPrefabPath = "Assets/Prefabs/TalkerNpc.prefab";
        public const string LecturerPrefabPath = "Assets/Prefabs/LecturerNpc.prefab";
        const string PlayerPrefabPath = "Assets/Prefabs/Player.prefab";
        // Player's idle sprite (pivot at the feet), reused for NPCs until they get their own art.
        const string NpcSpritePath = "Assets/Sprites/postac/postac_main/main_postac_basic.png";
        const string DialoguesDir = "Assets/Dialogues/";
        const string NpcScenePath = "Assets/Scenes/NpcTestScene.unity";
        const string TmpEssentialsPackage = "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";
        const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        const string PolishLetters = "ąćęłńóśźżĄĆĘŁŃÓŚŹŻ";

        static readonly Color TalkerTint = new Color(0.6f, 0.85f, 1f);
        static readonly Color SecondTalkerTint = new Color(1f, 0.75f, 0.85f);
        static readonly Color LecturerTint = new Color(1f, 0.85f, 0.55f);

        /// <summary>One-time import of the TextMeshPro setup files (default font, shaders, settings).</summary>
        [MenuItem("Zjazd/Import TextMeshPro Essentials")]
        public static void ImportTextMeshProEssentials()
        {
            if (AssetDatabase.LoadAssetAtPath<TMP_Settings>(TmpSettingsPath) == null)
            {
                // The import finishes after this method returns, so the font is checked on the next run.
                AssetDatabase.ImportPackage(Path.GetFullPath(TmpEssentialsPackage), false);
                Debug.Log("TextMeshPro essentials import started. Run this menu item again to check Polish letters.");
                return;
            }
            Debug.Log("TextMeshPro essentials are already imported.");
            CheckPolishLetters();
        }

        // The default font must show Polish letters (possibly through its fallback fonts).
        static void CheckPolishLetters()
        {
            var font = TMP_Settings.instance != null ? TMP_Settings.defaultFontAsset : null;
            if (font == null)
            {
                Debug.LogError("TextMeshPro has no default font. Run Zjazd/Import TextMeshPro Essentials.");
                return;
            }
            if (font.HasCharacters(PolishLetters, out var missing, true, true))
                Debug.Log("TextMeshPro default font shows all Polish letters.");
            else
                Debug.LogError("TextMeshPro default font is missing Polish letters: " + string.Join(" ", missing));
        }

        [MenuItem("Zjazd/Build NPC Test Scene")]
        public static void BuildNpcTestScene()
        {
            EnsurePrefabs();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.transform.position = new Vector3(0f, -2f, 0f);

            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow));
            camera.tag = "MainCamera";
            var cam = camera.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.35f, 0.55f, 0.35f);
            camera.transform.position = new Vector3(0f, -2f, -10f);
            camera.GetComponent<CameraFollow>().target = player.transform;

            AddDialogueToScene(player);

            // Talk-only NPC (base for #68).
            PlaceNpc(TalkerPrefabPath, new Vector3(-3f, 1f, 0f));
            // Same NPC type with answers: one answer without a reply, one hidden until the exam quest is done.
            var second = PlaceNpc(TalkerPrefabPath, new Vector3(3f, 1f, 0f));
            second.name = "TalkerNpc (pytanie)";
            second.GetComponent<SpriteRenderer>().color = SecondTalkerTint;
            SetDialogueFile(second.GetComponent<Npc>(), "student_coffee");

            EditorSceneManager.SaveScene(scene, NpcScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("NpcTestScene built at " + NpcScenePath);
        }

        /// <summary>Creates the dialogue box and NPC prefabs if they don't exist yet.</summary>
        public static void EnsurePrefabs()
        {
            if (TMP_Settings.instance == null || TMP_Settings.defaultFontAsset == null)
                throw new System.InvalidOperationException("Run Zjazd/Import TextMeshPro Essentials first.");

            Directory.CreateDirectory("Assets/Prefabs");
            if (!Exists(DialogueBoxPrefabPath)) CreateDialogueBoxPrefab();
            if (!Exists(TalkerPrefabPath)) CreateNpcPrefab<TalkerNpc>(TalkerPrefabPath, "TalkerNpc", TalkerTint, "student");
            if (!Exists(LecturerPrefabPath)) CreateNpcPrefab<LecturerNpc>(LecturerPrefabPath, "LecturerNpc", LecturerTint, "lecturer");
            AssetDatabase.Refresh();
        }

        /// <summary>
        /// Adds everything a scene needs for talking to NPCs: PlayerProgress and PlayerInteractor on this scene's
        /// player (Player.prefab itself is not changed), the dialogue box, and the dialogue runner.
        /// </summary>
        public static PlayerProgress AddDialogueToScene(GameObject player)
        {
            var progress = player.AddComponent<PlayerProgress>();
            var interactor = player.AddComponent<PlayerInteractor>();

            var boxPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(DialogueBoxPrefabPath);
            var box = (GameObject)PrefabUtility.InstantiatePrefab(boxPrefab);

            var runner = new GameObject("DialogueRunner").AddComponent<DialogueRunner>();
            Set(runner, "dialogueBox", box.GetComponent<DialogueBox>());
            Set(runner, "player", player.GetComponent<PlayerControls>());

            Set(interactor, "dialogueRunner", runner);
            Set(interactor, "playerProgress", progress);
            return progress;
        }

        public static GameObject PlaceNpc(string prefabPath, Vector3 position)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            var npc = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            npc.transform.position = position;
            return npc;
        }

        static void CreateNpcPrefab<T>(string path, string name, Color tint, string dialogueName) where T : Npc
        {
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            var playerRenderer = playerPrefab.GetComponent<SpriteRenderer>();
            var playerFeet = playerPrefab.GetComponent<BoxCollider2D>();

            var root = new GameObject(name, typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(T));
            root.transform.localScale = playerPrefab.transform.localScale;

            var renderer = root.GetComponent<SpriteRenderer>();
            renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(NpcSpritePath);
            renderer.sharedMaterial = playerRenderer.sharedMaterial;
            renderer.color = tint;
            // Sorted by the feet like the player, so global Y sorting works.
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            renderer.sortingLayerID = playerRenderer.sortingLayerID;

            // Solid only at the feet, same as the player's hitbox.
            var feet = root.GetComponent<BoxCollider2D>();
            feet.size = playerFeet.size;
            feet.offset = playerFeet.offset;

            SetDialogueFile(root.GetComponent<T>(), dialogueName);

            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        static void CreateDialogueBoxPrefab()
        {
            var root = new GameObject("DialogueBox", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            // Above the exam HUD.
            canvas.sortingOrder = 100;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;

            // Across the bottom of the screen, 200 high, with a 20 margin.
            var panel = Rect("Panel", root.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(20f, 20f), new Vector2(-20f, 220f));
            panel.gameObject.AddComponent<Image>().color = new Color(0.05f, 0.05f, 0.1f, 0.88f);

            // Left: speaker, NPC text and the hint under it.
            var left = Rect("Left", panel, new Vector2(0f, 0f), new Vector2(0.6f, 1f), new Vector2(24f, 16f), new Vector2(-12f, -16f));
            var speaker = Text("Speaker", left, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -34f), Vector2.zero,
                26, FontStyles.Bold, new Color(1f, 0.85f, 0.35f), TextAlignmentOptions.TopLeft);
            var line = Text("Line", left, Vector2.zero, Vector2.one, new Vector2(0f, 30f), new Vector2(0f, -40f),
                24, FontStyles.Normal, Color.white, TextAlignmentOptions.TopLeft);
            var hint = Text("Hint", left, Vector2.zero, new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 26f),
                18, FontStyles.Italic, new Color(0.75f, 0.75f, 0.8f), TextAlignmentOptions.BottomLeft);

            // Right: numbered answers stacked vertically.
            var answersArea = Rect("Right", panel, new Vector2(0.6f, 0f), Vector2.one, new Vector2(12f, 16f), new Vector2(-24f, -16f));
            var answers = Text("Answers", answersArea, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
                22, FontStyles.Normal, Color.white, TextAlignmentOptions.TopLeft);
            answers.lineSpacing = 20f;

            var box = root.AddComponent<DialogueBox>();
            Set(box, "panel", panel.gameObject);
            Set(box, "speakerText", speaker);
            Set(box, "lineText", line);
            Set(box, "hintText", hint);
            Set(box, "answersText", answers);

            panel.gameObject.SetActive(false);
            PrefabUtility.SaveAsPrefabAsset(root, DialogueBoxPrefabPath);
            Object.DestroyImmediate(root);
        }

        static RectTransform Rect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            return rect;
        }

        static TextMeshProUGUI Text(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax,
            float size, FontStyles style, Color color, TextAlignmentOptions alignment)
        {
            var rect = Rect(name, parent, anchorMin, anchorMax, offsetMin, offsetMax);
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = TMP_Settings.defaultFontAsset;
            text.fontSize = size;
            text.fontStyle = style;
            text.color = color;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.text = "";
            return text;
        }

        // One dialogue file per NPC: Assets/Dialogues/<dialogueName>.json
        static void SetDialogueFile(Npc npc, string dialogueName)
        {
            string path = DialoguesDir + dialogueName + ".json";
            var file = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
            if (file == null) throw new System.InvalidOperationException("Missing dialogue file " + path);
            Set(npc, "dialogueFile", file);
        }

        static bool Exists(string path) => AssetDatabase.LoadAssetAtPath<GameObject>(path) != null;

        public static void Set(Object target, string field, Object value)
        {
            if (value == null) throw new System.InvalidOperationException("Null reference for " + field);
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
