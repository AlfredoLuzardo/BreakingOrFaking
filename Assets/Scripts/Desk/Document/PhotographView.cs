using UnityEngine;
using UnityEngine.UI;

public class PhotographView : DocumentView
{
    private const string DateFormat = "MM.dd.yy";

    [SerializeField] private Image photo;
    [SerializeField] private RectTransform textArea;
    private Material defaultPhotoMaterial;

    public override bool CanShow(DocumentData data)
    {
        return data is PhotographData;
    }

    public override void Show(DocumentData data)
    {
        ClearContent();
        PhotographData photograph = (PhotographData)data;

        photo.sprite = photograph.Photo;
        defaultPhotoMaterial ??= photo.material;
        photo.material = photograph.PrintMaterial != null ? photograph.PrintMaterial : defaultPhotoMaterial;
        photo.enabled = photograph.Photo != null;

        if (photograph.HasInspectionDetail)
        {
            AddInspectionDetail(photograph);
        }

        AddSectionIfWritten(photograph.Caption);
        AddSectionIfWritten(photograph.Credit);

        if (!string.IsNullOrWhiteSpace(photograph.Date))
        {
            AddText(photograph.FormatDate(DateFormat), SectionStyle.Body, textArea);
        }
    }

    private void AddInspectionDetail(PhotographData photograph)
    {
        // Match the displayed picture so normalized coordinates exclude any letterboxing.
        GameObject imageArea = new GameObject("InspectionImageArea", typeof(RectTransform), typeof(AspectRatioFitter));
        imageArea.layer = photo.gameObject.layer;
        imageArea.transform.SetParent(photo.transform, false);
        AspectRatioFitter fitter = imageArea.GetComponent<AspectRatioFitter>();
        Rect spriteRect = photograph.Photo.rect;
        fitter.aspectRatio = spriteRect.width / spriteRect.height;
        fitter.aspectMode = photo.preserveAspect
            ? AspectRatioFitter.AspectMode.FitInParent : AspectRatioFitter.AspectMode.None;
        if (!photo.preserveAspect)
        {
            RectTransform imageRect = (RectTransform)imageArea.transform;
            imageRect.anchorMin = Vector2.zero;
            imageRect.anchorMax = Vector2.one;
            imageRect.sizeDelta = Vector2.zero;
        }
        Track(imageArea);

        SectionView detail = AddSection(photograph.InspectionDetail, imageArea.transform);
        detail.SetUpPhotoDetail();
        Rect area = photograph.InspectionArea;
        RectTransform target = (RectTransform)detail.transform;
        target.anchorMin = new Vector2(area.xMin, 1f - area.yMax);
        target.anchorMax = new Vector2(area.xMax, 1f - area.yMin);
        target.offsetMin = Vector2.zero;
        target.offsetMax = Vector2.zero;
    }

    private void AddSectionIfWritten(Section section)
    {
        if (section != null && !string.IsNullOrWhiteSpace(section.Text))
        {
            AddSection(section, textArea);
        }
    }
}
