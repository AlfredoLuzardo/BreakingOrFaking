using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultRowView : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text label;
    [SerializeField] private Color correctColor = new Color(0.78f, 0.9f, 0.76f);
    [SerializeField] private Color wrongColor = new Color(0.95f, 0.76f, 0.72f);

    [Header("Verdict stamp (optional)")]
    [SerializeField] private Image verdictStamp;
    [SerializeField] private Sprite correctStamp;
    [SerializeField] private Sprite wrongStamp;
    [SerializeField] private float correctStampAngle = -6f;
    [SerializeField] private float wrongStampAngle = 5f;
    [SerializeField] private Color summaryColor = new Color(0.27f, 0.26f, 0.24f);

    public void Setup(DecisionRecord decision)
    {
        background.color = decision.IsCorrect ? correctColor : wrongColor;
        bool hasStamp = ShowStamp(decision.IsCorrect);

        StringBuilder text = new StringBuilder();
        if (hasStamp)
        {
            AppendPrintedSummary(text, decision, summaryColor);
        }
        else
        {
            AppendSummary(text, decision);
        }
        if (!AppendContradictions(text, decision.Case))
        {
            text.AppendLine(decision.Case.IsTrue
                ? "Nothing contradicts the rules."
                : "This story should have been denied.");
        }

        label.text = text.ToString().TrimEnd();
    }

    private bool ShowStamp(bool isCorrect)
    {
        if (verdictStamp == null || correctStamp == null || wrongStamp == null)
        {
            return false;
        }

        verdictStamp.sprite = isCorrect ? correctStamp : wrongStamp;
        verdictStamp.SetNativeSize();
        verdictStamp.rectTransform.localEulerAngles = new Vector3(0f, 0f, isCorrect ? correctStampAngle : wrongStampAngle);
        verdictStamp.gameObject.SetActive(true);
        return true;
    }

    private static void AppendPrintedSummary(StringBuilder text, DecisionRecord decision, Color color)
    {
        text.AppendLine($"<b>{decision.Case.Title}</b>");
        text.AppendLine($"<i><color=#{ColorUtility.ToHtmlStringRGB(color)}>"
            + $"You {(decision.Approved ? "approved" : "denied")}  \u00b7  "
            + $"Answer: {(decision.Case.IsTrue ? "real" : "fake")}</color></i>");
    }

    private static void AppendSummary(StringBuilder text, DecisionRecord decision)
    {
        text.AppendLine($"<b>{decision.Case.Title}</b>");
        text.AppendLine($"You: {(decision.Approved ? "Approved" : "Denied")}     "
            + $"Answer: {(decision.Case.IsTrue ? "Real (approve)" : "Fake (deny)")}     "
            + $"<b>{(decision.IsCorrect ? "Correct" : "Wrong")}</b>");
    }

    private static bool AppendContradictions(StringBuilder text, StoryCase storyCase)
    {
        bool found = false;
        foreach (DocumentData document in storyCase.AllDocuments())
        {
            foreach (Section section in document.GetSections())
            {
                if (section == null)
                {
                    continue;
                }

                foreach (RuleData rule in section.ContradictedRules)
                {
                    if (rule != null)
                    {
                        found = true;
                        text.AppendLine($"• {document.DescribeLocation(section)}: \"{section.Text}\" contradicts \"{rule.Text}\"");
                    }
                }
            }
        }

        return found;
    }
}
