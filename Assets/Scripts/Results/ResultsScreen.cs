using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ResultsScreen : MonoBehaviour
{
    [SerializeField] private CampaignData campaign;
    [SerializeField] private TMP_Text headerText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text breakdownText;
    [Tooltip("Optional separate heading for the points box. When set, the breakdown text leaves out its own heading.")]
    [SerializeField] private TMP_Text pointsHeading;
    [SerializeField] private Transform rowContainer;
    [SerializeField] private ResultRowView rowPrefab;
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text continueButtonLabel;
    [SerializeField] private string briefingSceneName = "Briefing";
    [SerializeField] private string titleSceneName = "Title";
    [Tooltip("List the stories the player got wrong at the top, so the mistakes are the first thing they review.")]
    [SerializeField] private bool listMistakesFirst = true;

    private void Start()
    {
        bool isLastDay = campaign.IsLastDay(GameSession.DayIndex);

        headerText.text = isLastDay
            ? $"Day {GameSession.DayNumber} Results - Final Day"
            : $"Day {GameSession.DayNumber} Results";
        scoreText.text = isLastDay
            ? $"Day score: {GameSession.DayScore}    Final total: {GameSession.TotalScore}"
            : $"Day score: {GameSession.DayScore}    Total: {GameSession.TotalScore}";
        breakdownText.text = BuildBreakdown(isLastDay, pointsHeading == null);
        if (GameSession.UndecidedCount > 0)
        {
            scoreText.text += $"    Undecided: {GameSession.UndecidedCount}";
        }

        // OrderBy is stable, so stories keep their desk order within the wrong and right groups.
        IEnumerable<DecisionRecord> decisions = listMistakesFirst
            ? GameSession.Decisions.OrderBy(decision => decision.IsCorrect)
            : GameSession.Decisions;
        foreach (DecisionRecord decision in decisions)
        {
            ResultRowView row = Instantiate(rowPrefab, rowContainer);
            row.Setup(decision);
        }

        if (isLastDay)
        {
            continueButtonLabel.text = "Back to Main Menu";
            continueButton.onClick.AddListener(BackToTitle);
        }
        else
        {
            continueButton.onClick.AddListener(NextDay);
        }

        SelectDefaultButton(continueButton);
    }

    // Lets Enter / Space (or a gamepad's submit button) continue without reaching for the mouse.
    private static void SelectDefaultButton(Button button)
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(button.gameObject);
        }
    }

    // Lists where the day's points came from, with the points in a second column.
    private static string BuildBreakdown(bool isLastDay, bool includeHeading)
    {
        int freeWrongChecks = GameSession.WrongChecks - GameSession.PenalizedWrongChecks;

        StringBuilder text = new StringBuilder();
        if (includeHeading)
        {
            text.AppendLine("<b>Points</b>");
            text.AppendLine();
        }

        AppendRow(text, $"Correct calls ({GameSession.CorrectCalls})", Signed(GameSession.CorrectCallPoints));
        AppendRow(text, $"Wrong calls ({GameSession.WrongCalls})", Signed(GameSession.WrongCallPoints));
        AppendRow(text, $"Contradictions found ({GameSession.ContradictionsFound})", Signed(GameSession.ContradictionPoints));
        AppendRow(text, $"Wrong checks ({GameSession.WrongChecks}, {freeWrongChecks} free)", Signed(GameSession.WrongCheckPoints));
        text.AppendLine();
        AppendRow(text, "<b>Day score</b>", $"<b>{GameSession.DayScore}</b>");
        AppendRow(text, isLastDay ? "Final total" : "Total", GameSession.TotalScore.ToString());
        return text.ToString().TrimEnd();
    }

    private static void AppendRow(StringBuilder text, string label, string points)
    {
        text.AppendLine($"{label}<pos=80%>{points}");
    }

    private static string Signed(int points)
    {
        return points > 0 ? $"+{points}" : points.ToString();
    }

    private void NextDay()
    {
        GameSession.AdvanceToNextDay();
        SceneTransition.LoadScene(briefingSceneName, $"DAY {GameSession.DayIndex + 1}");
    }

    private void BackToTitle()
    {
        SceneTransition.LoadScene(titleSceneName);
    }
}
