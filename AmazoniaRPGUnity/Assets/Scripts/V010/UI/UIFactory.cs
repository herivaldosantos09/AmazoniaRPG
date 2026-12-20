using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace AmazoniaRPG.V010
{
    /// <summary>
    /// Utilitário para construir uGUI por código (sem prefabs), para a demo rodar
    /// numa cena vazia. Barras usam escala por âncoras (não dependem de Sprite).
    /// </summary>
    public static class UIFactory
    {
        private static Font _font;
        public static Font DefaultFont
        {
            get
            {
                // Unity 2022.2+ (inclui Unity 6) usa "LegacyRuntime.ttf" como fonte embutida.
                if (_font == null) _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return _font;
            }
        }

        public static Canvas CreateCanvas(string name, int sortingOrder)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        public static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        public static Image CreatePanel(string name, Transform parent, Color color, Vector2 anchorMin, Vector2 anchorMax)
        {
            var rt = CreateRect(name, parent, anchorMin, anchorMax);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            return img;
        }

        public static Text CreateText(string name, Transform parent, string content, int fontSize,
                                      Vector2 anchorMin, Vector2 anchorMax, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            var rt = CreateRect(name, parent, anchorMin, anchorMax);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = DefaultFont;
            t.text = content;
            t.fontSize = fontSize;
            t.alignment = alignment;
            t.color = Color.white;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            var shadow = rt.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
            shadow.effectDistance = new Vector2(2f, -2f);
            return t;
        }

        public static Button CreateButton(string name, Transform parent, string label, Color color,
                                          Vector2 anchorMin, Vector2 anchorMax, UnityAction onClick, int fontSize = 30)
        {
            var img = CreatePanel(name, parent, color, anchorMin, anchorMax);
            img.raycastTarget = true;
            var btn = img.gameObject.AddComponent<Button>();
            var colors = btn.colors;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
            colors.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
            colors.disabledColor = new Color(0.4f, 0.4f, 0.4f, 0.6f);
            btn.colors = colors;
            btn.targetGraphic = img;
            if (onClick != null) btn.onClick.AddListener(onClick);
            var txt = CreateText("Label", img.transform, label, fontSize, Vector2.zero, Vector2.one);
            txt.color = new Color(0.08f, 0.08f, 0.08f);
            Object.Destroy(txt.GetComponent<Shadow>());
            return btn;
        }

        public static void SetButtonLabel(Button b, string label)
        {
            var t = b != null ? b.GetComponentInChildren<Text>() : null;
            if (t != null) t.text = label;
        }

        /// <summary>Cria uma barra (fundo + preenchimento). Retorna o RectTransform do preenchimento.</summary>
        public static RectTransform CreateBar(string name, Transform parent, Color fill, Vector2 anchorMin, Vector2 anchorMax)
        {
            var bg = CreatePanel(name, parent, new Color(0f, 0f, 0f, 0.65f), anchorMin, anchorMax);
            var f = CreatePanel("Fill", bg.transform, fill, Vector2.zero, Vector2.one);
            var rt = f.rectTransform;
            rt.offsetMin = new Vector2(3f, 3f);
            rt.offsetMax = new Vector2(-3f, -3f);
            return rt;
        }

        public static void SetBarFill(RectTransform fill, float percent)
        {
            if (fill == null) return;
            fill.anchorMax = new Vector2(Mathf.Clamp01(percent), 1f);
        }
    }
}
