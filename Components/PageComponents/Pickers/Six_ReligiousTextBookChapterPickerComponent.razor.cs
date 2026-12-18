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

        public bool IsSet { get; set; }



        // Parameters
        public int? ReligiousTextChapterId { get; set; }

        [Parameter]
        public EventCallback OnChanged { get; set; }

        [Parameter]
        public required SelectedToBeReadCollection SelectedToBeReadCollection { get; set; }

        public bool IsDisplay { get => SelectedToBeReadCollection.SelectedReligiousTextBookChapter == null; }

        // Collections
        public IEnumerable<ReligiousTextBook> ReligiousTextBooks { get; set; } = [];
        public IEnumerable<ReligiousTextBookChapter> ReligiousTextBookChapters { get; set; } = [];
        public IEnumerable<ReligiousTextVersionLanguageBook> ReligiousTextVersionLanguageBooks { get; set; } = [];

        // Selections

        // public ReligiousTextBook? SelectedReligiousTextBook { get; set; }
        // public ReligiousTextBookChapter? SelectedReligiousTextBookChapter { get; set; }
        // public ReligiousTextVersion? SelectedReligiousTextVersion { get; set; }
        // public ReligiousTextLanguage? SelectedReligiousTextLanguage { get; set; }

        protected bool _loadingChapters = false;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await Refresh();

        }


        //protected void CleanReadCollection()
        //{
        //    SelectedToBeReadCollection ??= new();
        //    //SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
        //    SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
        //    SelectedToBeReadCollection.SelectedReligiousTextBookChapter = SelectedReligiousTextBookChapter;
        //    //SelectedToBeReadCollection.SelectedReligiousTextType = null;
        //    //SelectedToBeReadCollection.SelectedReligiousTextCategory = null;
        //    //SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
        //    //SelectedToBeReadCollection.SelectedReligiousTextBook = null;
        //}





        public async Task Refresh()
        {

            if (!ReligiousTextVersionLanguageBooks.Any() && SelectedToBeReadCollection.SelectedReligiousTextVersion != null)
            {
                try
                {
                    _loadingChapters = true;
                    ReligiousTextVersionLanguageBooks = await ReligiousTextVersionLanguageBookService.GetAsync(
                        new ReligiousTextVersionLanguageBookFilter() { ReligiousTextVersionId = SelectedToBeReadCollection.SelectedReligiousTextVersion?.Id }, Http);
                }
                finally
                {
                    _loadingChapters = false;
                }
            }
            // START: Religious Text Book Chapters

            if (!ReligiousTextBookChapters.Any() && SelectedToBeReadCollection.SelectedReligiousTextBook != null && SelectedToBeReadCollection.SelectedReligiousTextLanguage != null && SelectedToBeReadCollection.SelectedReligiousTextVersion != null)
            {
                try
                {
                    _loadingChapters = true;
                    var selectedBooks = ReligiousTextVersionLanguageBooks.Where(x => x.ReligiousTextVersionId == SelectedToBeReadCollection.SelectedReligiousTextVersion.Id &&
                x.ReligiousTextLanguageId == SelectedToBeReadCollection.SelectedReligiousTextLanguage.Id &&
                x.BookId == SelectedToBeReadCollection.SelectedReligiousTextBook.Id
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
            SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
            SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            ReligiousTextChapterId = null;
            IsSet = false;
            StateHasChanged();
        }


        public async Task SelectedReligiousTextBookChapterChanged(ReligiousTextBookChapter? item)
        {
            SelectedToBeReadCollection.SelectedReligiousTextBookChapter = item;
            // CleanReadCollection();
            IsSet = SelectedToBeReadCollection.SelectedReligiousTextBookChapter != null;
            StateHasChanged();
            await OnChanged.InvokeAsync();
        }

        internal async Task Load()
        {
            Reset();
            await Refresh();
            StateHasChanged();
        }

        public bool GetIsBreadcrumb() { return (SelectedToBeReadCollection.SelectedReligiousTextBook != null && SelectedToBeReadCollection.SelectedReligiousTextLanguage != null && !IsDisplay); }

        public string? GetBreadcrumbString()
        {
            return GetIsBreadcrumb() ?
                $"{SelectedToBeReadCollection.SelectedReligiousTextBookChapter!.Name}{(string.IsNullOrWhiteSpace(SelectedToBeReadCollection.SelectedReligiousTextBookChapter?.Translation) ? string.Empty : $" ({SelectedToBeReadCollection.SelectedReligiousTextBookChapter.Translation})")}" : null;
        }

    }
}
