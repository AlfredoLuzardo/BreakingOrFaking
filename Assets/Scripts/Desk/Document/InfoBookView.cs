using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// A closed book on the desk. Clicking it opens it to show the day's facts one page at a time.
public class InfoBookView : DocumentView, IPointerClickHandler
{
    [SerializeField] private GameObject cover;
    [SerializeField] private TMP_Text coverTitle;
    [SerializeField] private RectTransform openPages;
    [SerializeField] private RectTransform pageContent;
    [SerializeField] private Button closeButton;
    [SerializeField] private Vector2 closedSize = new Vector2(220f, 300f);
    [SerializeField] private Vector2 openSize = new Vector2(600f, 700f);
    [Tooltip("Look of the Previous / Next buttons. Leave Normal empty for plain coloured buttons.")]
    [SerializeField] private PageNavigation.ButtonStyle navigationStyle;

    private readonly List<Page> pages = new List<Page>();
    private InfoBookData book;
    private PageNavigation pageNavigation;
    private int pageIndex;
    private bool isOpen;

    public bool HasPages => pages.Count > 0;
    private int PageCount => pages.Count;

    private void Awake()
    {
        closeButton.onClick.AddListener(CloseBook);
    }

    public override bool CanShow(DocumentData data)
    {
        return data is InfoBookData;
    }

    public override void Show(DocumentData data)
    {
        Show(data as InfoBookData, null);
    }

    public void Show(InfoBookData data, IEnumerable<StoryCase> cases)
    {
        book = data;
        BuildPages(cases);
        pageIndex = 0;
        coverTitle.text = book != null ? book.Title : string.Empty;
        Close();
    }

    // Merges each case's info into pages, one page per heading, in the order headings first appear.
    private void BuildPages(IEnumerable<StoryCase> cases)
    {
        pages.Clear();
        if (cases == null)
        {
            return;
        }

        foreach (StoryCase storyCase in cases)
        {
            InfoPage info = storyCase != null ? storyCase.Info : null;
            if (info == null)
            {
                continue;
            }

            Page page = pages.Find(candidate => candidate.Heading == info.Heading);
            if (page == null)
            {
                page = new Page(info.Heading);
                pages.Add(page);
            }

            foreach (string fact in info.Facts)
            {
                if (!string.IsNullOrWhiteSpace(fact) && !page.Facts.Contains(fact))
                {
                    page.Facts.Add(fact);
                }
            }
        }

        pages.RemoveAll(page => page.Facts.Count == 0);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!isOpen && !eventData.dragging && eventData.button == PointerEventData.InputButton.Left)
        {
            Open();
        }
    }

    private void Open()
    {
        if (book == null)
        {
            return;
        }

        isOpen = true;
        SoundPlayer.PlayBookOpen();
        ((RectTransform)transform).sizeDelta = openSize;
        cover.SetActive(false);
        openPages.gameObject.SetActive(true);

        if (pageNavigation == null)
        {
            pageNavigation = new PageNavigation(openPages, coverTitle.font, PreviousPage, NextPage, navigationStyle);
        }

        ShowCurrentPage();
    }

    private void CloseBook()
    {
        SoundPlayer.PlayBookClose();
        Close();
    }

    private void Close()
    {
        isOpen = false;
        ClearContent();
        ((RectTransform)transform).sizeDelta = closedSize;
        cover.SetActive(true);
        openPages.gameObject.SetActive(false);
    }

    private void PreviousPage()
    {
        SetPage(pageIndex - 1);
    }

    private void NextPage()
    {
        SetPage(pageIndex + 1);
    }

    private void SetPage(int index)
    {
        if (index < 0 || index >= PageCount || index == pageIndex)
        {
            return;
        }

        pageIndex = index;
        SoundPlayer.PlayPageTurn();
        ShowCurrentPage();
    }

    private void ShowCurrentPage()
    {
        ClearContent();
        pageNavigation.Refresh(pageIndex, PageCount);

        if (PageCount == 0)
        {
            return;
        }

        Page page = pages[pageIndex];
        if (!string.IsNullOrWhiteSpace(page.Heading))
        {
            AddText(page.Heading, SectionStyle.Header, pageContent);
        }

        foreach (string fact in page.Facts)
        {
            AddText($"• {fact}", SectionStyle.Body, pageContent);
        }
    }

    private class Page
    {
        public Page(string heading)
        {
            Heading = heading;
        }

        public string Heading { get; }
        public List<string> Facts { get; } = new List<string>();
    }
}
