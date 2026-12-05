using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Photograph", menuName = "Breaking or Faking/Documents/Photograph")]
public class PhotographData : DocumentData
{
    [SerializeField] private Sprite photo;
    [Tooltip("Optional display treatment for this print, such as the archive's sepia tone.")]
    [SerializeField] private Material printMaterial;
    [SerializeField] private Section caption = new Section();
    [Tooltip("Who took the photo, e.g. \"Photo: J. Alvarez\".")]
    [SerializeField] private Section credit = new Section();
    [Tooltip("Magnifier clue area in the image, in 0–1 coordinates from the top left.")]
    [SerializeField] private Rect inspectionArea;
    [SerializeField] private Section inspectionDetail;

    public Sprite Photo => photo;
    public Material PrintMaterial => printMaterial;
    public Section Caption => caption;
    public Section Credit => credit;
    public Rect InspectionArea => inspectionArea;
    public Section InspectionDetail => inspectionDetail;
    public bool HasInspectionDetail => photo != null && inspectionArea.width > 0f && inspectionArea.height > 0f
        && inspectionDetail != null && !string.IsNullOrWhiteSpace(inspectionDetail.Text);
    public override string Label => "Photo";

    public override IEnumerable<Section> GetSections()
    {
        yield return caption;
        yield return credit;
        if (HasInspectionDetail)
        {
            yield return inspectionDetail;
        }
    }

    public override string DescribeLocation(Section section)
    {
        return section == inspectionDetail ? "Photo detail" : base.DescribeLocation(section);
    }
}
