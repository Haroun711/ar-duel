using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ARDuel.UI
{
    /// <summary>
    /// Small helpers that build the interface from code, so the project needs no
    /// canvas prefabs authored in the editor.
    /// </summary>
    public static class UIFactory
    {
        static Font cachedFont;
        static Sprite cachedWhite;

        public static Font DefaultFont
        {
            get
            {
                if (cachedFont == null) cachedFont = LoadFont();
                return cachedFont;
            }
        }

        static Font LoadFont()
        {
            Font font = null;
            try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
            catch (System.Exception) { }
            if (font == null)
            {
                try { font = Resources.GetBuiltinResource<Font>("Arial.ttf"); }
                catch (System.Exception) { }
            }
            if (font == null) Debug.LogWarning("[ARDuel] No built-in font found, UI text may be invisible.");
            return font;
        }

        public static Sprite White
        {
            get
            {
                if (cachedWhite == null)
                {
                    var texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                    texture.name = "UIWhite";
                    var pixels = new Color32[16];
                    for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);
                    texture.SetPixels32(pixels);
                    texture.Apply();
                    cachedWhite = Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 100f);
                }
                return cachedWhite;
            }
        }

        public static Canvas CreateCanvas(string name, int sortingOrder)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        public static RectTransform Place(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, y);
            return rect;
        }

        public static RectTransform Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        public static GameObject Panel(Transform parent, string name, Color color, bool fullScreen, bool blocksTaps)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);

            var image = go.GetComponent<Image>();
            image.color = color;
            image.sprite = White;
            image.type = Image.Type.Simple;
            image.raycastTarget = blocksTaps;

            var rect = (RectTransform)go.transform;
            if (fullScreen) Stretch(rect);
            return go;
        }

        public static Text Label(Transform parent, string name, string content, int size, TextAnchor anchor, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);

            var text = go.GetComponent<Text>();
            text.font = DefaultFont;
            text.fontSize = size;
            text.alignment = anchor;
            text.color = color;
            text.text = content;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        public static Button Button(Transform parent, string name, string label, UnityAction onClick, Color background)
        {
            GameObject go = Panel(parent, name, background, false, true);
            var button = go.AddComponent<Button>();
            button.targetGraphic = go.GetComponent<Image>();

            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.92f, 0.92f, 0.92f, 1f);
            colors.pressedColor = new Color(0.72f, 0.72f, 0.72f, 1f);
            colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.6f);
            button.colors = colors;

            if (onClick != null) button.onClick.AddListener(onClick);

            Text text = Label(go.transform, "Label", label, 40, TextAnchor.MiddleCenter, Color.white);
            Stretch((RectTransform)text.transform);
            return button;
        }

        public static InputField Field(Transform parent, string name, string placeholder, string initialValue)
        {
            GameObject go = Panel(parent, name, new Color(1f, 1f, 1f, 0.14f), false, true);
            var field = go.AddComponent<InputField>();

            Text text = Label(go.transform, "Text", initialValue, 36, TextAnchor.MiddleLeft, Color.white);
            RectTransform textRect = Stretch((RectTransform)text.transform);
            textRect.offsetMin = new Vector2(22f, 0f);
            textRect.offsetMax = new Vector2(-22f, 0f);

            Text placeholderText = Label(go.transform, "Placeholder", placeholder, 36, TextAnchor.MiddleLeft, new Color(1f, 1f, 1f, 0.45f));
            RectTransform placeholderRect = Stretch((RectTransform)placeholderText.transform);
            placeholderRect.offsetMin = new Vector2(22f, 0f);
            placeholderRect.offsetMax = new Vector2(-22f, 0f);

            field.textComponent = text;
            field.placeholder = placeholderText;
            field.text = initialValue;
            field.characterLimit = 32;
            field.contentType = InputField.ContentType.Standard;
            field.lineType = InputField.LineType.SingleLine;
            return field;
        }

        public static Image Bar(Transform parent, string name, Color color)
        {
            GameObject go = Panel(parent, name, color, false, false);
            var image = go.GetComponent<Image>();
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Horizontal;
            image.fillOrigin = (int)Image.OriginHorizontal.Left;
            image.fillAmount = 1f;
            return image;
        }

        public static Image Solid(Transform parent, string name, Color color, bool blocksTaps)
        {
            GameObject go = Panel(parent, name, color, false, blocksTaps);
            return go.GetComponent<Image>();
        }
    }
}
