using TMPro;
using UnityEngine;

public class SectionView : SelectableItem
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private float titleFontSize = 44f;
    [SerializeField] private float headerFontSize = 32f;
    [SerializeField] private float bodyFontSize = 26f;
    [Tooltip("Font for Title sections, e.g. a pixel font. Leave empty to use the label's own font.")]
    [SerializeField] private TMP_FontAsset titleFont;
    [Tooltip("Font for Header sections, e.g. a pixel font. Leave empty to use the label's own font.")]
    [SerializeField] private TMP_FontAsset headerFont;

    private TMP_FontAsset bodyFont;

    public Section Section { get; private set; }

    public void Setup(Section section)
    {
        Section = section;
        enabled = true;
        SetText(section.Text, section.Style);
    }

    // Item metadata and page headings are display-only, not selectable evidence.
    public void SetupText(string text, SectionStyle style)
    {
        Section = null;
        SetSelected(false);
        enabled = false;
        SetText(text, style);
    }

    private void SetText(string text, SectionStyle style)
    {
        if (bodyFont == null)
        {
            bodyFont = label.font;
        }

        label.text = text;
        TMP_FontAsset styleFont = style == SectionStyle.Title ? titleFont
            : style == SectionStyle.Header ? headerFont
            : null;
        bool useHeadingFont = styleFont != null;
        label.font = useHeadingFont ? styleFont : bodyFont;
        // The heading font has its own weight, so faking bold on top of it only smears the pixels.
        FontStyles headingStyle = useHeadingFont ? FontStyles.Normal : FontStyles.Bold;

        switch (style)
        {
            case SectionStyle.Title:
                label.fontSize = titleFontSize;
                label.fontStyle = headingStyle;
                break;
            case SectionStyle.Header:
                label.fontSize = headerFontSize;
                label.fontStyle = headingStyle;
                break;
            default:
                label.fontSize = bodyFontSize;
                label.fontStyle = FontStyles.Normal;
                break;
        }
    }
}
