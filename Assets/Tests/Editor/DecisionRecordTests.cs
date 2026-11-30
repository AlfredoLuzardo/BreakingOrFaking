using NUnit.Framework;

public class DecisionRecordTests
{
    [TearDown]
    public void TearDown()
    {
        TestData.DestroyAll();
    }

    [TestCase(true, true, true)]
    [TestCase(true, false, false)]
    [TestCase(false, true, false)]
    [TestCase(false, false, true)]
    public void IsCorrect_WhenDecisionMatchesCase(bool isTrue, bool approved, bool expected)
    {
        StoryCase storyCase = TestData.Case(null, isTrue);

        DecisionRecord decision = new DecisionRecord(storyCase, approved);

        Assert.AreEqual(expected, decision.IsCorrect);
        Assert.AreSame(storyCase, decision.Case);
        Assert.AreEqual(approved, decision.Approved);
    }
}
