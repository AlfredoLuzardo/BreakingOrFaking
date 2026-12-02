using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SectionView : SelectableItem
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private float titleFontSize = 44f;
    [SerializeField] private float headerFontSize = 32f;
    [SerializeField] private float bodyFontSize = 26f;
    [SerializeField, HideInInspector] private TMP_Text blurredLabel;

    private bool inspectionOnly;
    private Material sharpMaterial;
    private Material softMaterial;

    public Section Section { get; private set; }

    public void Setup(Section section)
    {
        Section = section;
        enabled = true;
        SetText(section.Text, section.Style);
        if (section.InspectionWords > 0 && !string.IsNullOrWhiteSpace(section.Text))
        {
            SetUpBlurredEnding(section.Text, section.InspectionWords);
        }
        else if (section.Style == SectionStyle.FinePrint)
        {
            inspectionOnly = true;
            SetInspectionEnabled(false);
            label.alpha = 0.55f;
            Soften(label);
        }
    }

    private void SetUpBlurredEnding(string text, int words)
    {
        int begin = text.Length;
        for (int word = 0; word < words && begin > 0; word++)
        {
            while (begin > 0 && char.IsWhiteSpace(text[begin - 1])) begin--;
            while (begin > 0 && !char.IsWhiteSpace(text[begin - 1])) begin--;
        }

        // The label controls the paragraph's layout. Its child draws over the same rect.
        const string clear = "<alpha=#00>";
        const string faded = "<alpha=#BA>";
        string prefix = text.Substring(0, begin);
        string suffix = text.Substring(begin);
        blurredLabel = Instantiate(label, label.rectTransform, false);
        blurredLabel.name = "Blurred ending";
        blurredLabel.raycastTarget = false;
        RectTransform overlay = blurredLabel.rectTransform;
        overlay.anchorMin = Vector2.zero;
        overlay.anchorMax = Vector2.one;
        overlay.offsetMin = Vector2.zero;
        overlay.offsetMax = Vector2.zero;
        label.text = prefix + clear + suffix;
        blurredLabel.text = clear + prefix + faded + suffix;
        Soften(blurredLabel);

        SetHighlightAlpha(0.12f, 0.28f);
        inspectionOnly = true;
        SetInspectionEnabled(false);
    }

    private void Soften(TMP_Text text)
    {
        sharpMaterial = text.fontSharedMaterial;
        if (sharpMaterial != null && sharpMaterial.HasProperty(ShaderUtilities.ID_OutlineSoftness))
        {
            softMaterial = new Material(sharpMaterial);
            softMaterial.SetFloat(ShaderUtilities.ID_OutlineSoftness, 0.65f);
            text.fontSharedMaterial = softMaterial;
        }
    }

    public void SetUpPhotoDetail()
    {
        inspectionOnly = true;
        label.gameObject.SetActive(false);
        SetHighlightAlpha(0f, 0.38f);
        SetInspectionEnabled(false);
    }

    public void SetInspectionEnabled(bool active)
    {
        if (inspectionOnly)
        {
            GetComponent<Image>().raycastTarget = active;
        }
    }

    public void RevealIn(SectionView magnifiedView)
    {
        if (blurredLabel != null)
        {
            magnifiedView.label.text = Section.Text;
            magnifiedView.blurredLabel.gameObject.SetActive(false);
        }
        else if (Section?.Style == SectionStyle.FinePrint)
        {
            magnifiedView.label.alpha = 1f;
            if (softMaterial != null)
            {
                magnifiedView.label.fontSharedMaterial = sharpMaterial;
            }
        }
    }

    private void OnDestroy()
    {
        if (softMaterial != null)
        {
            Destroy(softMaterial);
        }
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
        label.text = text;

        switch (style)
        {
            case SectionStyle.Title:
                label.fontSize = titleFontSize;
                label.fontStyle = FontStyles.Bold;
                break;
            case SectionStyle.Header:
                label.fontSize = headerFontSize;
                label.fontStyle = FontStyles.Bold;
                break;
            case SectionStyle.FinePrint:
                label.fontSize = bodyFontSize * 0.55f;
                label.fontStyle = FontStyles.Normal;
                break;
            default:
                label.fontSize = bodyFontSize;
                label.fontStyle = FontStyles.Normal;
                break;
        }
    }
}
