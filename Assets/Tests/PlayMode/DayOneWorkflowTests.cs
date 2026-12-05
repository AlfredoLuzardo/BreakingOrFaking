using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public class DayOneWorkflowTests
{
    private const float TimeoutSeconds = 20f;

    [UnityTest]
    public IEnumerator DayOne_VerifyAndStampStories_ShowsResultsAndOpensDayTwo()
    {
        yield return SceneManager.LoadSceneAsync("Title");
        yield return WaitForScene("Title");
        ClickButton("StartGameBtn");

        yield return WaitForScene("Briefing");
        Assert.That(ReadText("HeaderText"), Is.EqualTo("Day 1"));
        ClickButton("StartDayButton");

        yield return WaitForScene("Desk");
        Assert.That(ReadText("NewsRemainingText"), Is.EqualTo("News: 5"));
        Assert.That(ReadText("ScoreText"), Does.EndWith("Score: 0"));
        ClickButton("ApproveButton");

        yield return WaitForButton("DenyButton");
        Assert.That(ReadText("NewsRemainingText"), Is.EqualTo("News: 4"));
        Assert.That(ReadText("ScoreText"), Does.EndWith("Score: 100"));

        ClickText("The Riverside Museum opens to the public on November 7.");
        ClickText("Ensure all dates are correct.");
        Assert.That(ReadText("ResultText"), Is.EqualTo("CONTRADICTS"));
        Assert.That(ReadText("ScoreText"), Does.EndWith("Score: 125"));
        ClickButton("DenyButton");

        // Approve the repair cafe story, deliberately approve the false transit
        // survey, then approve the ferry fares story.
        for (int remaining = 3; remaining > 0; remaining--)
        {
            yield return WaitForButton("ApproveButton");
            ClickButton("ApproveButton");
            Assert.That(ReadText("NewsRemainingText"), Is.EqualTo($"News: {remaining - 1}"));
        }

        yield return WaitForButton("EndDayButton");
        ClickButton("EndDayButton");

        yield return WaitForScene("Results");
        Assert.That(ReadText("HeaderText"), Is.EqualTo("Day 1 Results"));
        Assert.That(ReadText("ScoreText"), Is.EqualTo("Day score: 375    Total: 375"));
        Assert.That(ReadText("BreakdownText"), Does.Contain("Correct calls (4)")
            .And.Contain("Wrong calls (1)").And.Contain("Contradictions found (1)"));
        Transform resultRows = GameObject.Find("RowScroll").GetComponent<ScrollRect>().content;
        Assert.That(resultRows.childCount, Is.EqualTo(5));

        ClickButton("ContinueButton");
        yield return WaitForScene("Briefing");
        Assert.That(ReadText("HeaderText"), Is.EqualTo("Day 2"));
    }

    private static IEnumerator WaitForScene(string sceneName)
    {
        yield return WaitFor(() =>
        {
            CanvasGroup transition = GameObject.Find("SceneTransition")?.GetComponent<CanvasGroup>();
            return SceneManager.GetActiveScene().name == sceneName
                && (transition == null || !transition.blocksRaycasts);
        }, $"the {sceneName} scene to finish loading");
        yield return null;
    }

    private static IEnumerator WaitForButton(string objectName)
    {
        return WaitFor(() => GameObject.Find(objectName)?.GetComponent<Button>()?.IsInteractable() == true,
            $"{objectName} to become interactable");
    }

    private static IEnumerator WaitFor(Func<bool> ready, string description)
    {
        float deadline = Time.realtimeSinceStartup + TimeoutSeconds;
        while (!ready())
        {
            Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline),
                $"Timed out waiting for {description}.");
            yield return null;
        }
    }

    private static string ReadText(string objectName)
    {
        TMP_Text label = GameObject.Find(objectName)?.GetComponent<TMP_Text>();
        Assert.That(label, Is.Not.Null, $"Missing text element {objectName}.");
        return label.text;
    }

    private static void ClickButton(string objectName)
    {
        Button button = GameObject.Find(objectName)?.GetComponent<Button>();
        Assert.That(button, Is.Not.Null, $"Missing button {objectName}.");
        Assert.That(button.IsInteractable(), Is.True, $"Button {objectName} cannot be clicked.");
        Click(button.gameObject);
    }

    private static void ClickText(string text)
    {
        TMP_Text label = Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None)
            .SingleOrDefault(candidate => candidate.text.Contains(text));
        Assert.That(label, Is.Not.Null, $"Missing selectable text '{text}'.");
        Click(label.gameObject);
    }

    private static void Click(GameObject target)
    {
        var click = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
        var handler = ExecuteEvents.ExecuteHierarchy(target, click, ExecuteEvents.pointerClickHandler);
        Assert.That(handler, Is.Not.Null, $"No pointer click handler for {target.name}.");
    }
}
