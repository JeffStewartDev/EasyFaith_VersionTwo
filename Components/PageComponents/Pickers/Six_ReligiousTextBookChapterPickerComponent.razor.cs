using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using EasyFaith_Bootstrap.Components.Service;
using Microsoft.AspNetCore.Components;

namespace EasyFaith_Bootstrap.Components.PageComponents.Pickers
{
    public partial class Six_ReligiousTextBookChapterPickerComponent
    {
        [Inject]
        protected HttpClient Http { get; set; }

        // Services
        [Inject]
        private ReligiousTextBookChapterService ReligiousTextBookChapterService { get; set; }

        [Inject]
        private ReligiousTextVersionLanguageBookService ReligiousTextVersionLanguageBookService { get; set; }


        // Parameters
        public int? ReligiousTextChapterId { get; set; }

        [Parameter]
        public EventCallback<SelectedToBeReadCollection> OnChanged { get; set; }

        public bool IsDisplay { get => SelectedReligiousTextBookChapter == null; }

        // Collections
        public IEnumerable<ReligiousTextBook> ReligiousTextBooks { get; set; } = [];
        public IEnumerable<ReligiousTextBookChapter> ReligiousTextBookChapters { get; set; } = [];
        public IEnumerable<ReligiousTextVersionLanguageBook> ReligiousTextVersionLanguageBooks { get; set; } = [];

        // Selections

        public ReligiousTextBook? SelectedReligiousTextBook { get; set; }
        public ReligiousTextBookChapter? SelectedReligiousTextBookChapter { get; set; }
        public ReligiousTextVersion? SelectedReligiousTextVersion { get; set; }
        public ReligiousTextLanguage? SelectedReligiousTextLanguage { get; set; }
        public SelectedToBeReadCollection? SelectedToBeReadCollection { get; set; }

        protected bool _loadingChapters = false;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await Refresh();

        }


        protected void CleanReadCollection()
        {
            SelectedToBeReadCollection ??= new();
            //SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
            SelectedToBeReadCollection.ReligiousTextBookChapterVerses = [];
            SelectedToBeReadCollection.SelectedReligiousTextBookChapter = SelectedReligiousTextBookChapter;
            //SelectedToBeReadCollection.SelectedReligiousTextType = null;
            //SelectedToBeReadCollection.SelectedReligiousTextCategory = null;
            //SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            //SelectedToBeReadCollection.SelectedReligiousTextBook = null;
        }





        public async Task Refresh()
        {

            if (!ReligiousTextVersionLanguageBooks.Any() && SelectedReligiousTextVersion != null)
            {
                try
                {
                    _loadingChapters = true;
                    ReligiousTextVersionLanguageBooks = await ReligiousTextVersionLanguageBookService.GetAsync(
                        new ReligiousTextVersionLanguageBookFilter() { ReligiousTextVersionId = SelectedReligiousTextVersion?.Id }, Http);
                }
                finally
                {
                    _loadingChapters = false;
                }
            }
            // START: Religious Text Book Chapters

            if (!ReligiousTextBookChapters.Any() && SelectedReligiousTextBook != null && SelectedReligiousTextLanguage != null && SelectedReligiousTextVersion != null)
            {
                try
                {
                    _loadingChapters = true;
                    var selectedBooks = ReligiousTextVersionLanguageBooks.Where(x => x.ReligiousTextVersionId == SelectedReligiousTextVersion.Id &&
                x.ReligiousTextLanguageId == SelectedReligiousTextLanguage.Id &&
                x.BookId == SelectedReligiousTextBook.Id
                ).ToList();

                    List<ReligiousTextBookChapter> chapters = [];
                    foreach (var item in selectedBooks) // Should be one
                    {
                        chapters.AddRange(await ReligiousTextBookChapterService.GetAsync(new ReligiousTextBookChapterFilter() { RtvlbId = item.Id }, Http));
                    }
                    ReligiousTextBookChapters = chapters.OrderBy(x => x.Number);
                }
                finally
                {
                    _loadingChapters = false;
                }
            }

        }


        public void Reset()
        {
            ReligiousTextBooks = [];
            ReligiousTextBookChapters = [];
            ReligiousTextVersionLanguageBooks = [];
            SelectedReligiousTextBookChapter = null;
            SelectedReligiousTextLanguage = null;
            SelectedReligiousTextVersion = null;
            ReligiousTextChapterId = null;
            StateHasChanged();
        }


        public async Task SelectedReligiousTextBookChapterChanged(ReligiousTextBookChapter? item)
        {
            SelectedReligiousTextBookChapter = item;
            CleanReadCollection();
            await OnChanged.InvokeAsync(SelectedToBeReadCollection);
        }

        internal async Task Load(SelectedToBeReadCollection item)
        {
            SelectedToBeReadCollection = item;
            Reset();
            SelectedReligiousTextVersion = SelectedToBeReadCollection.SelectedReligiousTextVersion;
            SelectedReligiousTextLanguage = SelectedToBeReadCollection.SelectedReligiousTextLanguage;
            SelectedReligiousTextBook = SelectedToBeReadCollection.SelectedReligiousTextBook;
            await Refresh();
        }

        public bool GetIsBreadcrumb() { return (SelectedReligiousTextBook != null && SelectedReligiousTextLanguage != null && !IsDisplay); }

        public string? GetBreadcrumbString()
        {
            return GetIsBreadcrumb() ?
                $"{SelectedReligiousTextBookChapter!.Name}{(string.IsNullOrWhiteSpace(SelectedReligiousTextBookChapter?.Translation) ? string.Empty : $" ({SelectedReligiousTextBookChapter.Translation})")}" : null;
        }

    }
}
