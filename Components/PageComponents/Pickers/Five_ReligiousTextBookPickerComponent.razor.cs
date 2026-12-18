using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using EasyFaith_Bootstrap.Components.Service;
using Microsoft.AspNetCore.Components;

namespace EasyFaith_Bootstrap.Components.PageComponents.Pickers
{
    public partial class Five_ReligiousTextBookPickerComponent
    {
        [Inject]
        protected HttpClient Http { get; set; }

        // Services
        [Inject]
        private ReligiousTextBookService ReligiousTextBookService { get; set; }

        [Inject]
        private ReligiousTextVersionLanguageBookService ReligiousTextVersionLanguageBookService { get; set; }


        // Parameters
        public int? ReligiousTextBookId { get; set; }

        [Parameter]
        public EventCallback<SelectedToBeReadCollection> OnChanged { get; set; }

        public bool IsDisplay { get => SelectedReligiousTextBook == null; }

        // Collections
        public IEnumerable<ReligiousTextBook> ReligiousTextBooks { get; set; } = [];
        public IEnumerable<ReligiousTextVersionLanguageBook> ReligiousTextVersionLanguageBooks { get; set; } = [];

        // Selections

        public ReligiousTextLanguage? SelectedReligiousTextLanguage { get; set; }
        public ReligiousTextBook? SelectedReligiousTextBook { get; set; }
        public ReligiousTextVersion? SelectedReligiousTextVersion { get; set; }
        public SelectedToBeReadCollection? SelectedToBeReadCollection { get; set; }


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
            SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            //SelectedToBeReadCollection.SelectedReligiousTextType = null;
            //SelectedToBeReadCollection.SelectedReligiousTextCategory = null;
            //SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            SelectedToBeReadCollection.SelectedReligiousTextBook = SelectedReligiousTextBook;
        }





        public async Task Refresh()
        {







            if (!ReligiousTextVersionLanguageBooks.Any() && SelectedReligiousTextVersion != null)
            {
                ReligiousTextVersionLanguageBooks = await ReligiousTextVersionLanguageBookService.GetAsync(
                    new ReligiousTextVersionLanguageBookFilter() { ReligiousTextVersionId = SelectedReligiousTextVersion?.Id }, Http);
            }
            // START: Religious Text Books

            if (!ReligiousTextBooks.Any() && SelectedReligiousTextLanguage != null && SelectedReligiousTextVersion != null)
            {

                var versionLanguageBookIds = ReligiousTextVersionLanguageBooks.Where(x =>
                x.ReligiousTextLanguageId == SelectedReligiousTextLanguage.Id &&
                x.ReligiousTextVersionId == SelectedReligiousTextVersion.Id
                ).Distinct();

                var bookList = ReligiousTextBooks.ToList();
                foreach (var item in versionLanguageBookIds)
                {
                    bookList.AddRange(await ReligiousTextBookService.GetAsync(new ReligiousTextBookFilter() { Id = item.BookId }, Http));
                }
                ReligiousTextBooks = bookList.OrderBy(x => x.SortOrder);
            }

            if (ReligiousTextBookId != null && SelectedReligiousTextBook == null)
            {
                SelectedReligiousTextBook = ReligiousTextBooks.FirstOrDefault(x => x.Id == ReligiousTextBookId);
                CleanReadCollection();
                await OnChanged.InvokeAsync(SelectedToBeReadCollection);
            }
            else
                if ((ReligiousTextBooks ?? []).Count() == 1)
                {
                    SelectedReligiousTextBook = ReligiousTextBooks!.FirstOrDefault();
                    CleanReadCollection();
                    await OnChanged.InvokeAsync(SelectedToBeReadCollection);
                }
            // END: Religious Text Books
        }


        public void Reset()
        {
            ReligiousTextBooks = [];
            ReligiousTextVersionLanguageBooks = [];
            SelectedReligiousTextLanguage = null;
            SelectedReligiousTextBook = null;
            SelectedReligiousTextVersion = null;
            ReligiousTextBookId = null;
        }


        public async Task SelectedReligiousTextBookChanged(ReligiousTextBook? item)
        {
            SelectedReligiousTextBook = item;
            CleanReadCollection();
            await OnChanged.InvokeAsync(SelectedToBeReadCollection);
        }

        internal async Task Load(SelectedToBeReadCollection item)
        {
            SelectedToBeReadCollection = item;
            Reset();
            SelectedReligiousTextLanguage = item.SelectedReligiousTextLanguage;
            SelectedReligiousTextVersion = item.SelectedReligiousTextVersion;
            SelectedReligiousTextBook = item.SelectedReligiousTextBook;
            await Refresh();
        }

        public bool GetIsBreadcrumb()
        {
            bool result = (
                SelectedReligiousTextLanguage != null &&
                ReligiousTextBooks.Count() > 1 &&
                !IsDisplay);
            return result;
        }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? SelectedReligiousTextBook!.Name : null; }

    }
}
