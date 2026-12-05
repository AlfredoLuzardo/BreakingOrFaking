using System;
using System.Linq;
using NUnit.Framework;

public class DocumentDataTests
{
    [TearDown]
    public void TearDown()
    {
        TestData.DestroyAll();
    }

    [Test]
    public void TryGetDate_ValidDate_ParsesMonthDayYear()
    {
        PhotographData photo = TestData.Photo("10312026");

        Assert.IsTrue(photo.TryGetDate(out DateTime date));
        Assert.AreEqual(new DateTime(2026, 10, 31), date);
    }

    [TestCase("")]
    [TestCase("13312026")]
    [TestCase("2026-10-31")]
    [TestCase("1031202")]
    public void TryGetDate_InvalidDate_ReturnsFalse(string value)
    {
        PhotographData photo = TestData.Photo(value);

        Assert.IsFalse(photo.TryGetDate(out _));
    }

    [Test]
    public void FormatDate_ValidDate_UsesFormat()
    {
        PhotographData photo = TestData.Photo("11022026");

        Assert.AreEqual("November 2, 2026", photo.FormatDate("MMMM d, yyyy"));
    }

    [Test]
    public void FormatDate_InvalidDate_ReturnsRawValue()
    {
        PhotographData photo = TestData.Photo("not a date");

        Assert.AreEqual("not a date", photo.FormatDate("MMMM d, yyyy"));
    }

    [Test]
    public void HasContradictions_NoLinkedRules_IsFalse()
    {
        Assert.IsFalse(TestData.Photo().HasContradictions());
    }

    [Test]
    public void HasContradictions_LinkedRule_IsTrue()
    {
        Assert.IsTrue(TestData.Photo("", TestData.Rule()).HasContradictions());
    }

    [Test]
    public void HasContradictions_OnlyEmptyRuleSlot_IsFalse()
    {
        Assert.IsFalse(TestData.Photo("", (RuleData)null).HasContradictions());
    }

    [Test]
    public void Contradicts_OnlyForLinkedRule()
    {
        RuleData linked = TestData.Rule("Linked");
        RuleData other = TestData.Rule("Other");
        Section caption = TestData.Photo("", linked).Caption;

        Assert.IsTrue(caption.Contradicts(linked));
        Assert.IsFalse(caption.Contradicts(other));
        Assert.IsFalse(caption.Contradicts(null));
    }

    [Test]
    public void Photograph_GetSections_ReturnsCaptionAndCredit()
    {
        PhotographData photo = TestData.Photo();

        CollectionAssert.AreEqual(new[] { photo.Caption, photo.Credit }, photo.GetSections());
    }

    [Test]
    public void Article_GetSections_ReturnsSectionsFromEveryPage()
    {
        ArticleData article = TestData.Article("Title", 2, 0, 3);

        Assert.AreEqual(5, article.GetSections().Count());
    }

    [Test]
    public void Article_DescribeLocation_NamesPageOfSection()
    {
        ArticleData article = TestData.Article("Title", 1, 2);

        Assert.AreEqual("Page 1", article.DescribeLocation(article.Pages[0].Description[0]));
        Assert.AreEqual("Page 2", article.DescribeLocation(article.Pages[1].Description[1]));
    }

    [Test]
    public void Article_DescribeLocation_UnknownSection_ReturnsLabel()
    {
        ArticleData article = TestData.Article("Title", 1);

        Assert.AreEqual(article.Label, article.DescribeLocation(new Section()));
    }
}
