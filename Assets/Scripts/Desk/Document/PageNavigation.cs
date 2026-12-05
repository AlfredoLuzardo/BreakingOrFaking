using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// The Previous / "Page 1 / 3" / Next footer at the bottom of a document.
public class PageNavigation
{
    public const float ReservedHeight = 96f;

    private const float DefaultLabelFontSize = 22f;

    // Optional look for the Previous / Next buttons and the page number.
    // Leave Normal empty for plain coloured buttons, and Font empty to use the document's font.
    [System.Serializable]
    public struct ButtonStyle
    {
        [Tooltip("Normal button, e.g. button_dark. Leave empty for plain coloured buttons.")]
        public Sprite normal;
        [Tooltip("While held down, e.g. button_dark_pressed.")]
        public Sprite pressed;
        [Tooltip("When there is no previous / next page, e.g. button_disabled.")]
        public Sprite disabled;
        [Tooltip("Font for the button labels and page number, e.g. a pixel font. Leave empty to use the document's font.")]
        public TMP_FontAsset font;
        [Tooltip("Label size. For a pixel font use a whole multiple of its pixel size (Press Start 2P: 8, 16, 24).")]
        public float fontSize;

        public bool IsSet => normal != null;
    }

    private static readonly Color ButtonColor = new Color(0.16f, 0.24f, 0.25f);
    private static readonly Color PageNumberColor = new Color(0.15f, 0.15f, 0.15f);

    private readonly int layer;
    private readonly TMP_FontAsset font;
    private readonly ButtonStyle style;
    private readonly float labelFontSize;
    private readonly RectTransform root;
    private readonly Button previousButton;
    private readonly Button nextButton;
    private readonly TMP_Text pageNumberText;

    public PageNavigation(RectTransform owner, TMP_FontAsset font, UnityAction onPrevious, UnityAction onNext,
        ButtonStyle style = default)
    {
        layer = owner.gameObject.layer;
        this.font = style.font != null ? style.font : font;
        this.style = style;
        labelFontSize = style.fontSize > 0f ? style.fontSize : DefaultLabelFontSize;
        root = CreateRoot(owner);
        previousButton = CreateButton("PreviousPage", "Previous", 0f, 0.27f, onPrevious);
        nextButton = CreateButton("NextPage", "Next", 0.73f, 1f, onNext);

        pageNumberText = CreateLabel("PageNumber", root);
        SetHorizontalAnchors(pageNumberText.rectTransform, 0.27f, 0.73f);
        pageNumberText.color = PageNumberColor;
    }

    public bool IsVisible => root.gameObject.activeSelf;

    public void Refresh(int pageIndex, int pageCount)
    {
        root.gameObject.SetActive(pageCount > 1);
        previousButton.interactable = pageIndex > 0;
        nextButton.interactable = pageIndex + 1 < pageCount;
        pageNumberText.text = pageCount > 0 ? $"Page {pageIndex + 1} / {pageCount}" : string.Empty;
    }

    private RectTransform CreateRoot(RectTransform owner)
    {
        RectTransform rect = CreateObject("PageNavigation", owner);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.offsetMin = new Vector2(30f, 30f);
        rect.offsetMax = new Vector2(-30f, 74f);
        return rect;
    }

    private Button CreateButton(string name, string text, float left, float right, UnityAction onClick)
    {
        RectTransform rect = CreateObject(name, root, typeof(Image), typeof(Button));
        SetHorizontalAnchors(rect, left, right);

        Image background = rect.GetComponent<Image>();
        Button button = rect.GetComponent<Button>();
        button.targetGraphic = background;

        if (style.IsSet)
        {
            background.sprite = style.normal;
            background.type = Image.Type.Sliced;
            background.color = Color.white;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState
            {
                highlightedSprite = style.normal,
                selectedSprite = style.normal,
                pressedSprite = style.pressed,
                disabledSprite = style.disabled,
            };
        }
        else
        {
            background.color = ButtonColor;
        }
        button.onClick.AddListener(onClick);

        TMP_Text label = CreateLabel("Label", rect);
        SetHorizontalAnchors(label.rectTransform, 0f, 1f);
        label.text = text;
        label.color = Color.white;
        return button;
    }

    private TMP_Text CreateLabel(string name, Transform parent)
    {
        TMP_Text label = CreateObject(name, parent, typeof(TextMeshProUGUI)).GetComponent<TMP_Text>();
        label.font = font;
        label.fontSize = labelFontSize;
        if (style.font != null)
        {
            // Match the other pixel-font buttons, which are all caps.
            label.fontStyle = FontStyles.UpperCase;
        }

        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        return label;
    }

    private RectTransform CreateObject(string name, Transform parent, params System.Type[] components)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform));
        gameObject.layer = layer;
        foreach (System.Type component in components)
        {
            gameObject.AddComponent(component);
        }

        RectTransform rect = (RectTransform)gameObject.transform;
        rect.SetParent(parent, false);
        return rect;
    }

    private static void SetHorizontalAnchors(RectTransform rect, float left, float right)
    {
        rect.anchorMin = new Vector2(left, 0f);
        rect.anchorMax = new Vector2(right, 1f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
