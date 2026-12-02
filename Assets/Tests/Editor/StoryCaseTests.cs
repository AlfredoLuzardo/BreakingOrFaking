using System.Linq;
using NUnit.Framework;

public class StoryCaseTests
{
    [TearDown]
    public void TearDown()
    {
        TestData.DestroyAll();
    }

    [Test]
    public void AllDocuments_ReturnsArticleThenEvidence()
    {
        ArticleData article = TestData.Article("Title");
        PhotographData photo = TestData.Photo();
        StoryCase storyCase = TestData.Case(article, true, photo);

        CollectionAssert.AreEqual(new DocumentData[] { article, photo }, storyCase.AllDocuments().ToList());
    }

    [Test]
    public void AllDocuments_SkipsEmptyEvidenceSlots()
    {
        ArticleData article = TestData.Article("Title");
        PhotographData photo = TestData.Photo();
        StoryCase storyCase = TestData.Case(article, true, null, photo);

        CollectionAssert.AreEqual(new DocumentData[] { article, photo }, storyCase.AllDocuments().ToList());
    }

    [Test]
    public void AllDocuments_WithoutArticle_ReturnsOnlyEvidence()
    {
        PhotographData photo = TestData.Photo();
        StoryCase storyCase = TestData.Case(null, true, photo);

        CollectionAssert.AreEqual(new DocumentData[] { photo }, storyCase.AllDocuments().ToList());
    }

    [Test]
    public void Title_UsesArticleTitle()
    {
        StoryCase storyCase = TestData.Case(TestData.Article("Harbor shuttle"), true);

        Assert.AreEqual("Harbor shuttle", storyCase.Title);
    }

    [Test]
    public void Title_WithoutArticle_UsesAssetName()
    {
        StoryCase storyCase = TestData.Case(null, true);

        Assert.AreEqual(storyCase.name, storyCase.Title);
    }

    [Test]
    public void Info_DefaultsToEmpty()
    {
        StoryCase storyCase = TestData.Case(null, true);

        Assert.IsNotNull(storyCase.Info);
        Assert.IsEmpty(storyCase.Info.Facts);
    }
}
