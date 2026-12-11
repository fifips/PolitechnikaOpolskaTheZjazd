using System.IO;
using TheZjazd.Dialogue.EditorTools;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace TheZjazd.Game.EditorTools
{
    /// <summary>
    /// Builds Assets/Resources/GameSession.prefab: the object that lives for the whole game, with the HUD canvas.
    /// Running the menu again overwrites the prefab (and any hand edits in it).
    /// </summary>
    public static class GameSessionBuilder
    {
        const string PrefabPath = "Assets/Resources/" + GameSession.PrefabResourceName + ".prefab";
        const string EctsIconPath = "Assets/Sprites/HUD/ects.png";
        const string ClockIconPath = "Assets/Sprites/HUD/zegar.png";
        const string HourglassIconPath = "Assets/Sprites/HUD/klepsydra.png";
        const string BarsFramePath = "Assets/Sprites/HUD/paski_ramka.png";
        const string HealthFillPath = "Assets/Sprites/HUD/pasek_zdrowie.png";
        const string EnergyFillPath = "Assets/Sprites/HUD/pasek_energia.png";
        const string DigitsFolder = "Assets/Sprites/HUD/Cyfry/";

        const float ScreenMargin = 20f;
        const float IconSpacing = 10f;
        const float RowSpacing = 6f;
        // The ECTS badge (smooth art) is sized by height; the pixel-art clock and hourglass by a whole-ish scale
        // that makes them about as tall, so they stay sharp.
        const float IconHeight = 41f;
        const float SmallIconHeight = 28f;
        const float PixelIconScale = 1.5f;
        // Pixel-art scales: the bars at 3x, all numbers at 1x.
        const float BarsScale = 3f;
        const float DigitScale = 1f;
        // Every number box on the right is at least this wide, so the icons line up in a column.
        const string NumberBoxSample = "00:00";
        // Fill positions in the bars image's pixels (from its top-left corner).
        static readonly Vector2 HealthFillPixel = new Vector2(10f, 3f);
        static readonly Vector2 EnergyFillPixel = new Vector2(11f, 13f);
        // The faded ECTS badge in the value row (Pula), so it isn't confused with the main ECTS total.
        static readonly Color FadedIconTint = new Color(0.7f, 0.7f, 0.7f, 1f);

        [MenuItem("Zjazd/Build GameSession Prefab")]
        public static void BuildPrefab()
        {
            // Pixel-art icons stay sharp with Point filtering; the big ECTS badge is scaled down, so it is smoothed instead.
            var ectsSprite = ImportSprite(EctsIconPath, FilterMode.Bilinear, true);
            var clockSprite = ImportSprite(ClockIconPath, FilterMode.Point, false);
            var hourglassSprite = ImportSprite(HourglassIconPath, FilterMode.Point, false);
            var barsFrameSprite = ImportSprite(BarsFramePath, FilterMode.Point, false);
            var healthFillSprite = ImportSprite(HealthFillPath, FilterMode.Point, false);
            var energyFillSprite = ImportSprite(EnergyFillPath, FilterMode.Point, false);
            var glyphs = DigitGlyphs();

            var root = new GameObject(GameSession.PrefabResourceName);
            var session = root.AddComponent<GameSession>();

            var canvasObject = new GameObject("HudCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(root.transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            // Below the dialogue box (100); the HUD sits at the top, the dialogue box at the bottom.
            canvas.sortingOrder = 10;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            var hud = canvasObject.AddComponent<Hud>();

            // Top-left: health and energy bars.
            var left = Column("Left", canvasObject.transform, new Vector2(0f, 1f), new Vector2(ScreenMargin, -ScreenMargin), TextAnchor.UpperLeft);
            var barsFrame = Icon("Bars", left, barsFrameSprite, barsFrameSprite.rect.width * BarsScale, barsFrameSprite.rect.height * BarsScale, Color.white);
            var healthFill = BarFill("HealthFill", barsFrame.transform, healthFillSprite, HealthFillPixel);
            var energyFill = BarFill("EnergyFill", barsFrame.transform, energyFillSprite, EnergyFillPixel);

            // Top-right, one row under another: game clock (or during a mission the hourglass countdown),
            // ECTS total, and during a mission the value row (Pula). Every number box is at least as wide as "00:00"
            // with the number at its right end, so the icons line up in a column and don't move when numbers change.
            var right = Column("Right", canvasObject.transform, new Vector2(1f, 1f), new Vector2(-ScreenMargin, -ScreenMargin), TextAnchor.UpperRight);
            var clockRow = Row("ClockRow", right, TextAnchor.MiddleRight);
            Icon("ClockIcon", clockRow, clockSprite, clockSprite.rect.width * PixelIconScale, clockSprite.rect.height * PixelIconScale, Color.white);
            var gameTimeDigits = Digits("GameTimeDigits", clockRow, glyphs, DigitScale, TextAnchor.MiddleRight, "0:00", NumberBoxSample);

            var countdownRow = Row("CountdownRow", right, TextAnchor.MiddleRight);
            Icon("HourglassIcon", countdownRow, hourglassSprite, hourglassSprite.rect.width * PixelIconScale, hourglassSprite.rect.height * PixelIconScale, Color.white);
            var countdownDigits = Digits("CountdownDigits", countdownRow, glyphs, DigitScale, TextAnchor.MiddleRight, "0:00", NumberBoxSample);

            var ectsRow = Row("EctsRow", right, TextAnchor.MiddleRight);
            var ectsIcon = Icon("EctsIcon", ectsRow, ectsSprite, IconHeight * ectsSprite.rect.width / ectsSprite.rect.height, IconHeight, Color.white);
            var ectsDigits = Digits("EctsDigits", ectsRow, glyphs, DigitScale, TextAnchor.MiddleRight, "0.0", NumberBoxSample);

            var valueRow = Row("ValueRow", right, TextAnchor.MiddleRight);
            var valueIcon = Icon("ValueIcon", valueRow, ectsSprite, SmallIconHeight * ectsSprite.rect.width / ectsSprite.rect.height, SmallIconHeight, FadedIconTint);
            var valueDigits = Digits("ValueDigits", valueRow, glyphs, DigitScale, TextAnchor.MiddleRight, "0.0", NumberBoxSample);

            NpcBuilder.Set(hud, "healthFill", healthFill);
            NpcBuilder.Set(hud, "energyFill", energyFill);
            NpcBuilder.Set(hud, "ectsIcon", ectsIcon);
            NpcBuilder.Set(hud, "ectsDigits", ectsDigits);
            NpcBuilder.Set(hud, "clockRow", clockRow.gameObject);
            NpcBuilder.Set(hud, "gameTimeDigits", gameTimeDigits);
            NpcBuilder.Set(hud, "countdownRow", countdownRow.gameObject);
            NpcBuilder.Set(hud, "countdownDigits", countdownDigits);
            NpcBuilder.Set(hud, "valueRow", valueRow.gameObject);
            NpcBuilder.Set(hud, "valueIcon", valueIcon);
            NpcBuilder.Set(hud, "valueDigits", valueDigits);
            NpcBuilder.Set(session, "hud", hud);

            countdownRow.gameObject.SetActive(false);
            valueRow.gameObject.SetActive(false);
            Directory.CreateDirectory("Assets/Resources");
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            Debug.Log("GameSession prefab built at " + PrefabPath);
        }

        static Sprite ImportSprite(string path, FilterMode filter, bool mipmaps)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer == null) throw new System.InvalidOperationException("Missing HUD image " + path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = filter;
            importer.mipmapEnabled = mipmaps;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // Glyphs in HudDigits order: cyfra_0..cyfra_9, then ':' and '.'.
        static Sprite[] DigitGlyphs()
        {
            var glyphs = new Sprite[HudDigits.GlyphCount];
            for (int digit = 0; digit <= 9; digit++)
                glyphs[HudDigits.GlyphIndex((char)('0' + digit))] = ImportSprite(DigitsFolder + "cyfra_" + digit + ".png", FilterMode.Point, false);
            glyphs[HudDigits.GlyphIndex(':')] = ImportSprite(DigitsFolder + "dwukropek.png", FilterMode.Point, false);
            glyphs[HudDigits.GlyphIndex('.')] = ImportSprite(DigitsFolder + "kropka.png", FilterMode.Point, false);
            return glyphs;
        }

        // A vertical stack pinned to a screen corner (or nested in another stack).
        static RectTransform Column(string name, Transform parent, Vector2 corner, Vector2 offset, TextAnchor alignment)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = corner;
            rect.anchoredPosition = offset;
            var layout = rect.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = alignment;
            layout.spacing = RowSpacing;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            // Only the outer stacks size themselves; a nested one is sized by its parent's layout.
            if (parent.GetComponent<LayoutGroup>() == null)
            {
                var fitter = rect.gameObject.AddComponent<ContentSizeFitter>();
                fitter.horizontalFit = fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }
            return rect;
        }

        // Icon and number side by side.
        static RectTransform Row(string name, Transform parent, TextAnchor alignment)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            var layout = rect.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = alignment;
            layout.spacing = IconSpacing;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            return rect;
        }

        static Image Icon(string name, Transform parent, Sprite sprite, float width, float height, Color tint)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent, false);
            image.sprite = sprite;
            image.color = tint;
            image.preserveAspect = true;
            image.raycastTarget = false;
            var size = image.gameObject.AddComponent<LayoutElement>();
            size.preferredWidth = size.minWidth = width;
            size.preferredHeight = size.minHeight = height;
            return image;
        }

        // The coloured part of a bar, laid over the frame's empty trough and cut from the right by Image.fillAmount.
        static Image BarFill(string name, Transform frame, Sprite sprite, Vector2 pixel)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            var rect = image.rectTransform;
            rect.SetParent(frame, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(pixel.x * BarsScale, -pixel.y * BarsScale);
            rect.sizeDelta = new Vector2(sprite.rect.width * BarsScale, sprite.rect.height * BarsScale);
            image.sprite = sprite;
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Horizontal;
            image.fillOrigin = (int)Image.OriginHorizontal.Left;
            image.fillAmount = 1f;
            image.raycastTarget = false;
            return image;
        }

        // A number drawn with the digit sprites. widestUsual: the widest text normally shown; the box never gets
        // narrower than that, so the icon next to it doesn't move when the number changes (e.g. 9:59 -> 10:00).
        static DigitDisplay Digits(string name, Transform parent, Sprite[] glyphs, float scale, TextAnchor alignment,
            string sample, string widestUsual)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            var layout = rect.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = alignment;
            // One digit pixel between characters.
            layout.spacing = scale;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;

            var display = rect.gameObject.AddComponent<DigitDisplay>();
            var serialized = new SerializedObject(display);
            var glyphsProperty = serialized.FindProperty("glyphs");
            glyphsProperty.arraySize = glyphs.Length;
            for (int i = 0; i < glyphs.Length; i++) glyphsProperty.GetArrayElementAtIndex(i).objectReferenceValue = glyphs[i];
            serialized.FindProperty("scale").floatValue = scale;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            rect.gameObject.AddComponent<LayoutElement>().minWidth = Mathf.Ceil(display.WidthOf(widestUsual));
            display.SetText(sample);
            return display;
        }
    }
}
