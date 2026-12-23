using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using EasyFaith_Bootstrap.Components.Service;
using Microsoft.AspNetCore.Components;

namespace EasyFaith_Bootstrap.Components.PageComponents.Pickers
{
    public partial class Four_ReligiousTextLanguagePickerComponent
    {
        [Inject]
        protected HttpClient Http { get; set; }

        // Services
        [Inject]
        private ReligiousTextLanguageService ReligiousTextLanguageService { get; set; }

        [Inject]
        private ReligiousTextVersionLanguageBookService ReligiousTextVersionLanguageBookService { get; set; }

        public bool IsSet { get; set; }
        public bool IsAutoSet { get; set; }
        public bool IsLoading { get; set; }


        // Parameters
        public int? ReligiousTextLanguageId { get; set; }

        public bool IsDisplay { get => SelectedToBeReadCollection.SelectedReligiousTextLanguage == null; }

        [Parameter]
        public EventCallback OnChanged { get; set; }

        [Parameter]
        public required SelectedToBeReadCollection SelectedToBeReadCollection { get; set; }

        // Collections
        public IEnumerable<ReligiousTextLanguage> AllLanguages { get; set; } = [];
        public IEnumerable<ReligiousTextVersionLanguageBook> ReligiousTextVersionLanguageBooks { get; set; } = [];
        public IEnumerable<ReligiousTextLanguage> VersionLanguages
        {
            get
            {

                var versionLanguageIds = ReligiousTextVersionLanguageBooks.Select(x => x.ReligiousTextLanguageId).Distinct();
                return AllLanguages.Where(x => versionLanguageIds.Contains(x.Id));
            }
        }

        // Selections

        // public ReligiousTextVersion? SelectedReligiousTextVersion { get; set; }

        // public ReligiousTextLanguage? SelectedReligiousTextLanguage { get; set; }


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
                if (!AllLanguages.Any())
                {
                    AllLanguages = await ReligiousTextLanguageService.GetAsync(new ReligiousTextLanguageFilter() { }, Http);
                }
                // START: Religious Text Version Language Book

                if (!ReligiousTextVersionLanguageBooks.Any() && SelectedToBeReadCollection.SelectedReligiousTextVersion != null)
                {
                    ReligiousTextVersionLanguageBooks = await ReligiousTextVersionLanguageBookService.GetAsync(
                        new ReligiousTextVersionLanguageBookFilter() { ReligiousTextVersionId = SelectedToBeReadCollection.SelectedReligiousTextVersion?.Id }, Http);
                }

                if (ReligiousTextLanguageId != null && SelectedToBeReadCollection.SelectedReligiousTextLanguage == null)
                {
                    SelectedToBeReadCollection.SelectedReligiousTextLanguage = VersionLanguages.FirstOrDefault(x => x.Id == ReligiousTextLanguageId);
                }


                if (SelectedToBeReadCollection.SelectedReligiousTextLanguage == null && VersionLanguages.Count() == 1)
                {
                    SelectedToBeReadCollection.SelectedReligiousTextLanguage = VersionLanguages.FirstOrDefault();
                    // CleanReadCollection();
                    IsSet = SelectedToBeReadCollection.SelectedReligiousTextLanguage != null;
                    IsAutoSet = true;
                    StateHasChanged();
                    await OnChanged.InvokeAsync();
                }
                // END: Religious Text Version Language Book
            }
            finally
            {
                IsLoading = false;
            }

        }


        public async void Reset()
        {
            AllLanguages = [];
            ReligiousTextVersionLanguageBooks = [];
            SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
            SelectedToBeReadCollection.SelectedReligiousTextBook = null;
            SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
            ReligiousTextLanguageId = null;
            IsSet = false;
            await Refresh();
            StateHasChanged();
        }


        public async Task SelectedReligiousTextLanguageChanged(ReligiousTextLanguage? item)
        {
            SelectedToBeReadCollection.SelectedReligiousTextLanguage = item;
            // CleanReadCollection();
            IsSet = SelectedToBeReadCollection.SelectedReligiousTextLanguage != null;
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
            return (
                SelectedToBeReadCollection.SelectedReligiousTextVersion != null &&
                VersionLanguages.Count() > 1 &&
                !IsDisplay
                );
        }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? SelectedToBeReadCollection.SelectedReligiousTextLanguage!.Name : null; }

    }
}
