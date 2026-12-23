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

        public bool IsSet { get; set; }
        public bool IsAutoSet { get; set; }
        public bool IsLoading { get; set; }



        // Parameters
        public int? ReligiousTextBookId { get; set; }

        [Parameter]
        public EventCallback OnChanged { get; set; }

        [Parameter]
        public required SelectedToBeReadCollection SelectedToBeReadCollection { get; set; }

        public bool IsDisplay { get => SelectedToBeReadCollection.SelectedReligiousTextBook == null; }

        // Collections
        public IEnumerable<ReligiousTextBook> ReligiousTextBooks { get; set; } = [];
        public IEnumerable<ReligiousTextVersionLanguageBook> ReligiousTextVersionLanguageBooks { get; set; } = [];

        // Selections

        // public ReligiousTextLanguage? SelectedReligiousTextLanguage { get; set; }
        // public ReligiousTextBook? SelectedReligiousTextBook { get; set; }
        // public ReligiousTextVersion? SelectedReligiousTextVersion { get; set; }


        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await Refresh();

        }




        public async Task Refresh()
        {

            try
            {
                IsLoading = true;
                StateHasChanged();
                if (!ReligiousTextVersionLanguageBooks.Any() && SelectedToBeReadCollection.SelectedReligiousTextVersion != null)
                {
                    ReligiousTextVersionLanguageBooks = await ReligiousTextVersionLanguageBookService.GetAsync(
                        new ReligiousTextVersionLanguageBookFilter() { ReligiousTextVersionId = SelectedToBeReadCollection.SelectedReligiousTextVersion?.Id }, Http);
                }
                // START: Religious Text Books

                if (!ReligiousTextBooks.Any() && SelectedToBeReadCollection.SelectedReligiousTextLanguage != null && SelectedToBeReadCollection.SelectedReligiousTextVersion != null)
                {

                    var versionLanguageBookIds = ReligiousTextVersionLanguageBooks.Where(x =>
                    x.ReligiousTextLanguageId == SelectedToBeReadCollection.SelectedReligiousTextLanguage.Id &&
                    x.ReligiousTextVersionId == SelectedToBeReadCollection.SelectedReligiousTextVersion.Id
                    ).Distinct();

                    var bookList = ReligiousTextBooks.ToList();
                    foreach (var item in versionLanguageBookIds)
                    {
                        bookList.AddRange(await ReligiousTextBookService.GetAsync(new ReligiousTextBookFilter() { Id = item.BookId }, Http));
                    }
                    ReligiousTextBooks = bookList.OrderBy(x => x.SortOrder);
                }

                if (ReligiousTextBookId != null && SelectedToBeReadCollection.SelectedReligiousTextBook == null)
                {
                    SelectedToBeReadCollection.SelectedReligiousTextBook = ReligiousTextBooks.FirstOrDefault(x => x.Id == ReligiousTextBookId);
                    // CleanReadCollection();
                    IsAutoSet = true;
                    IsSet = SelectedToBeReadCollection.SelectedReligiousTextBook != null;
                    await OnChanged.InvokeAsync();
                }
                else
                    if ((ReligiousTextBooks ?? []).Count() == 1)
                    {
                        SelectedToBeReadCollection.SelectedReligiousTextBook = ReligiousTextBooks!.FirstOrDefault();
                        // CleanReadCollection();
                        IsSet = SelectedToBeReadCollection.SelectedReligiousTextBook != null;
                        IsAutoSet = true;
                        await OnChanged.InvokeAsync();
                    }
                // END: Religious Text Books
            }
            finally
            {
                IsLoading = false;
            }
        }


        public async void Reset()
        {
            ReligiousTextBooks = [];
            ReligiousTextVersionLanguageBooks = [];
            //SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
            //SelectedToBeReadCollection.SelectedReligiousTextBook = null;
            //SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
            ReligiousTextBookId = null;
            IsSet = false;
            await Refresh();
            StateHasChanged();
        }


        public async Task SelectedReligiousTextBookChanged(ReligiousTextBook? item)
        {
            SelectedToBeReadCollection.SelectedReligiousTextBook = item;
            // CleanReadCollection();
            IsSet = SelectedToBeReadCollection.SelectedReligiousTextBook != null;
            StateHasChanged();
            await OnChanged.InvokeAsync();
        }

        internal async Task Load()
        {
            Reset();
            StateHasChanged();
        }

        public bool GetIsBreadcrumb()
        {
            bool result = (
                SelectedToBeReadCollection.SelectedReligiousTextLanguage != null &&
                ReligiousTextBooks.Count() > 1 &&
                !IsDisplay);
            return result;
        }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? SelectedToBeReadCollection.SelectedReligiousTextBook!.Name : null; }

    }
}
