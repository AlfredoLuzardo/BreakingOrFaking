using NUnit.Framework;

public class CampaignDataTests
{
    [TearDown]
    public void TearDown()
    {
        TestData.DestroyAll();
    }

    [Test]
    public void GetDay_ReturnsDayAtIndex()
    {
        DayData first = TestData.Day();
        DayData second = TestData.Day();
        CampaignData campaign = TestData.Campaign(first, second);

        Assert.AreSame(first, campaign.GetDay(0));
        Assert.AreSame(second, campaign.GetDay(1));
    }

    [Test]
    public void GetDay_ClampsOutOfRangeIndex()
    {
        DayData first = TestData.Day();
        DayData last = TestData.Day();
        CampaignData campaign = TestData.Campaign(first, last);

        Assert.AreSame(first, campaign.GetDay(-1));
        Assert.AreSame(last, campaign.GetDay(5));
    }

    [Test]
    public void IsLastDay_OnlyForFinalIndexOrLater()
    {
        CampaignData campaign = TestData.Campaign(TestData.Day(), TestData.Day(), TestData.Day());

        Assert.IsFalse(campaign.IsLastDay(0));
        Assert.IsFalse(campaign.IsLastDay(1));
        Assert.IsTrue(campaign.IsLastDay(2));
        Assert.IsTrue(campaign.IsLastDay(3));
    }

    [Test]
    public void GetAddedRules_FirstDay_IsEmpty()
    {
        CampaignData campaign = TestData.Campaign(TestData.Day(TestData.Rule()));

        Assert.IsEmpty(campaign.GetAddedRules(0));
    }

    [Test]
    public void GetAddedRules_ReturnsOnlyNewRules()
    {
        RuleData kept = TestData.Rule("Kept");
        RuleData added = TestData.Rule("Added");
        CampaignData campaign = TestData.Campaign(TestData.Day(kept), TestData.Day(kept, added));

        CollectionAssert.AreEqual(new[] { added }, campaign.GetAddedRules(1));
    }

    [Test]
    public void GetRemovedRules_FirstDay_IsEmpty()
    {
        CampaignData campaign = TestData.Campaign(TestData.Day(TestData.Rule()));

        Assert.IsEmpty(campaign.GetRemovedRules(0));
    }

    [Test]
    public void GetRemovedRules_ReturnsOnlyDroppedRules()
    {
        RuleData kept = TestData.Rule("Kept");
        RuleData removed = TestData.Rule("Removed");
        CampaignData campaign = TestData.Campaign(TestData.Day(kept, removed), TestData.Day(kept));

        CollectionAssert.AreEqual(new[] { removed }, campaign.GetRemovedRules(1));
    }

    [Test]
    public void RuleChanges_IgnoreEmptyRuleSlots()
    {
        RuleData rule = TestData.Rule();
        CampaignData campaign = TestData.Campaign(TestData.Day(rule, null), TestData.Day((RuleData)null));

        Assert.IsEmpty(campaign.GetAddedRules(1));
        CollectionAssert.AreEqual(new[] { rule }, campaign.GetRemovedRules(1));
    }
}
