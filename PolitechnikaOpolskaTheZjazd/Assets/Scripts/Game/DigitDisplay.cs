using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TheZjazd.Game
{
    /// <summary>
    /// Shows a number with the pixel-art digit sprites instead of a font: one Image per character,
    /// laid out by the HorizontalLayoutGroup on this object. Characters without a sprite are skipped.
    /// </summary>
    [RequireComponent(typeof(HorizontalLayoutGroup))]
    public class DigitDisplay : MonoBehaviour
    {
        // Order as in HudDigits: 0-9, ':', '.'.
        [SerializeField] Sprite[] glyphs = new Sprite[HudDigits.GlyphCount];
        [Tooltip("How many screen pixels one pixel of a digit takes.")]
        [SerializeField] float scale = 1.5f;

        readonly List<Image> _images = new List<Image>();
        string _shown;

        public void SetText(string text)
        {
            // Called every frame by the HUD; only rebuild when the text really changed.
            if (text == _shown) return;
            _shown = text;

            CollectExistingImages();
            int used = 0;
            foreach (char character in text)
            {
                int index = HudDigits.GlyphIndex(character);
                if (index < 0 || glyphs[index] == null) continue;
                ShowGlyph(ImageAt(used), glyphs[index]);
                used++;
            }
            for (int i = used; i < _images.Count; i++) _images[i].gameObject.SetActive(false);
        }

        /// <summary>Width in screen pixels of the given text, e.g. to keep a box at least as wide as "00:00".</summary>
        public float WidthOf(string text)
        {
            float width = 0f;
            int count = 0;
            foreach (char character in text)
            {
                int index = HudDigits.GlyphIndex(character);
                if (index < 0 || glyphs[index] == null) continue;
                width += glyphs[index].rect.width * scale;
                count++;
            }
            if (count > 1) width += (count - 1) * GetComponent<HorizontalLayoutGroup>().spacing;
            return width;
        }

        // The images may come from the prefab (built in the editor), so pick them up before reusing them.
        void CollectExistingImages()
        {
            if (_images.Count > 0) return;
            foreach (Transform child in transform)
                if (child.TryGetComponent(out Image image)) _images.Add(image);
        }

        Image ImageAt(int position)
        {
            if (position < _images.Count) return _images[position];

            var image = new GameObject("Glyph", typeof(RectTransform), typeof(Image), typeof(LayoutElement)).GetComponent<Image>();
            image.transform.SetParent(transform, false);
            image.raycastTarget = false;
            _images.Add(image);
            return image;
        }

        void ShowGlyph(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            var size = image.GetComponent<LayoutElement>();
            size.preferredWidth = size.minWidth = sprite.rect.width * scale;
            size.preferredHeight = size.minHeight = sprite.rect.height * scale;
            image.gameObject.SetActive(true);
        }
    }
}
