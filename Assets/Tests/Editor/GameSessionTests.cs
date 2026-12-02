using NUnit.Framework;

public class GameSessionTests
{
    [SetUp]
    public void SetUp()
    {
        GameSession.StartNewGame();
    }

    [TearDown]
    public void TearDown()
    {
        GameSession.StartNewGame();
        TestData.DestroyAll();
    }

    private static DecisionRecord Decision(bool isTrue, bool approved)
    {
        return new DecisionRecord(TestData.Case(null, isTrue), approved);
    }

    [Test]
    public void StartNewGame_ResetsDayIndexAndTotalScore()
    {
        GameSession.AdvanceToNextDay();
        GameSession.AddContradictionFound(25);
        GameSession.FinishDay(0);

        GameSession.StartNewGame();

        Assert.AreEqual(0, GameSession.DayIndex);
        Assert.AreEqual(0, GameSession.TotalScore);
        Assert.AreEqual(0, GameSession.DayScore);
        Assert.IsEmpty(GameSession.Decisions);
    }

    [Test]
    public void BeginDay_SetsDayNumberAndResetsDayStats()
    {
        GameSession.AddDecision(Decision(true, true), 100);
        GameSession.AddContradictionFound(25);
        GameSession.AddWrongCheck(-10);

        GameSession.BeginDay(2);

        Assert.AreEqual(2, GameSession.DayNumber);
        Assert.AreEqual(0, GameSession.DayScore);
        Assert.IsEmpty(GameSession.Decisions);
        Assert.AreEqual(0, GameSession.CorrectCalls);
        Assert.AreEqual(0, GameSession.ContradictionsFound);
        Assert.AreEqual(0, GameSession.WrongChecks);
        Assert.AreEqual(0, GameSession.PenalizedWrongChecks);
    }

    [Test]
    public void BeginDay_KeepsDayIndexAndTotalScore()
    {
        GameSession.AdvanceToNextDay();
        GameSession.AddContradictionFound(25);
        GameSession.FinishDay(0);

        GameSession.BeginDay(2);

        Assert.AreEqual(1, GameSession.DayIndex);
        Assert.AreEqual(25, GameSession.TotalScore);
    }

    [Test]
    public void AddDecision_Correct_CountsAsCorrectCall()
    {
        GameSession.AddDecision(Decision(true, true), 100);

        Assert.AreEqual(1, GameSession.CorrectCalls);
        Assert.AreEqual(100, GameSession.CorrectCallPoints);
        Assert.AreEqual(0, GameSession.WrongCalls);
        Assert.AreEqual(100, GameSession.DayScore);
        Assert.AreEqual(1, GameSession.Decisions.Count);
    }

    [Test]
    public void AddDecision_Wrong_CountsAsWrongCall()
    {
        GameSession.AddDecision(Decision(false, true), -50);

        Assert.AreEqual(0, GameSession.CorrectCalls);
        Assert.AreEqual(1, GameSession.WrongCalls);
        Assert.AreEqual(-50, GameSession.WrongCallPoints);
        Assert.AreEqual(-50, GameSession.DayScore);
    }

    [Test]
    public void AddContradictionFound_AddsPointsToDayScore()
    {
        GameSession.AddContradictionFound(25);
        GameSession.AddContradictionFound(25);

        Assert.AreEqual(2, GameSession.ContradictionsFound);
        Assert.AreEqual(50, GameSession.ContradictionPoints);
        Assert.AreEqual(50, GameSession.DayScore);
    }

    [Test]
    public void AddWrongCheck_FreeCheck_IsNotPenalized()
    {
        GameSession.AddWrongCheck(0);

        Assert.AreEqual(1, GameSession.WrongChecks);
        Assert.AreEqual(0, GameSession.PenalizedWrongChecks);
        Assert.AreEqual(0, GameSession.DayScore);
    }

    [Test]
    public void AddWrongCheck_WithPenalty_IsPenalized()
    {
        GameSession.AddWrongCheck(-10);

        Assert.AreEqual(1, GameSession.WrongChecks);
        Assert.AreEqual(1, GameSession.PenalizedWrongChecks);
        Assert.AreEqual(-10, GameSession.WrongCheckPoints);
        Assert.AreEqual(-10, GameSession.DayScore);
    }

    [Test]
    public void FinishDay_AddsDayScoreToTotalAndRecordsUndecided()
    {
        GameSession.AddDecision(Decision(true, true), 100);
        GameSession.FinishDay(2);

        Assert.AreEqual(100, GameSession.TotalScore);
        Assert.AreEqual(2, GameSession.UndecidedCount);
    }

    [Test]
    public void FinishDay_TotalScoreAddsUpAcrossDays()
    {
        GameSession.BeginDay(1);
        GameSession.AddDecision(Decision(true, true), 100);
        GameSession.FinishDay(0);

        GameSession.AdvanceToNextDay();
        GameSession.BeginDay(2);
        GameSession.AddDecision(Decision(true, false), -50);
        GameSession.FinishDay(0);

        Assert.AreEqual(50, GameSession.TotalScore);
        Assert.AreEqual(-50, GameSession.DayScore);
    }

    [Test]
    public void AdvanceToNextDay_IncrementsDayIndex()
    {
        GameSession.AdvanceToNextDay();
        GameSession.AdvanceToNextDay();

        Assert.AreEqual(2, GameSession.DayIndex);
    }
}
