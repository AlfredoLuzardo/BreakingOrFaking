using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Creates in-memory data assets for tests and sets their private serialized fields.
public static class TestData
{
    private static readonly List<Object> created = new List<Object>();

    public static T Create<T>(string name = null) where T : ScriptableObject
    {
        T instance = ScriptableObject.CreateInstance<T>();
        instance.name = name ?? typeof(T).Name;
        created.Add(instance);
        return instance;
    }

    public static void DestroyAll()
    {
        foreach (Object instance in created)
        {
            if (instance != null)
            {
                Object.DestroyImmediate(instance);
            }
        }

        created.Clear();
    }

    public static void Edit(Object target, System.Action<SerializedObject> edit)
    {
        SerializedObject serialized = new SerializedObject(target);
        edit(serialized);
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    public static void SetList(SerializedProperty list, params Object[] items)
    {
        list.arraySize = items.Length;
        for (int i = 0; i < items.Length; i++)
        {
            list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }

    public static RuleData Rule(string name = "Rule")
    {
        return Create<RuleData>(name);
    }

    public static DayData Day(params RuleData[] rules)
    {
        DayData day = Create<DayData>();
        Edit(day, serialized => SetList(serialized.FindProperty("rules"), rules));
        return day;
    }

    public static CampaignData Campaign(params DayData[] days)
    {
        CampaignData campaign = Create<CampaignData>();
        Edit(campaign, serialized => SetList(serialized.FindProperty("days"), days));
        return campaign;
    }

    public static StoryCase Case(ArticleData article, bool isTrue, params DocumentData[] evidence)
    {
        StoryCase storyCase = Create<StoryCase>("Case");
        Edit(storyCase, serialized =>
        {
            serialized.FindProperty("article").objectReferenceValue = article;
            serialized.FindProperty("isTrue").boolValue = isTrue;
            SetList(serialized.FindProperty("evidence"), evidence);
        });
        return storyCase;
    }

    public static PhotographData Photo(string date = "", params RuleData[] captionRules)
    {
        PhotographData photo = Create<PhotographData>();
        Edit(photo, serialized =>
        {
            serialized.FindProperty("date").stringValue = date;
            SetList(serialized.FindProperty("caption.contradictedRules"), captionRules);
        });
        return photo;
    }

    // Each entry in sectionsPerPage adds a page with that many empty sections.
    public static ArticleData Article(string title, params int[] sectionsPerPage)
    {
        ArticleData article = Create<ArticleData>();
        Edit(article, serialized =>
        {
            serialized.FindProperty("title").stringValue = title;
            SerializedProperty pages = serialized.FindProperty("pages");
            pages.arraySize = sectionsPerPage.Length;
            for (int i = 0; i < sectionsPerPage.Length; i++)
            {
                pages.GetArrayElementAtIndex(i).FindPropertyRelative("description").arraySize = sectionsPerPage[i];
            }
        });
        return article;
    }
}
