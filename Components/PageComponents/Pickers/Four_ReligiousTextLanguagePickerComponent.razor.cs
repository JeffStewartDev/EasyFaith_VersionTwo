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

        // Parameters
        public int? ReligiousTextLanguageId { get; set; }

        public bool IsDisplay { get => SelectedReligiousTextLanguage == null; }

        [Parameter]
        public EventCallback<SelectedToBeReadCollection> OnChanged { get; set; }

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

        public ReligiousTextVersion? SelectedReligiousTextVersion { get; set; }

        public ReligiousTextLanguage? SelectedReligiousTextLanguage { get; set; }
        public SelectedToBeReadCollection? SelectedToBeReadCollection { get; set; }


        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await Refresh();
        }



        protected void CleanReadCollection()
        {
            SelectedToBeReadCollection ??= new();
            SelectedToBeReadCollection.SelectedReligiousTextLanguage = SelectedReligiousTextLanguage;
            SelectedToBeReadCollection.ReligiousTextBookChapterVerses = [];
            SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            //SelectedToBeReadCollection.SelectedReligiousTextType = null;
            //SelectedToBeReadCollection.SelectedReligiousTextCategory = null;
            //SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            SelectedToBeReadCollection.SelectedReligiousTextBook = null;
        }




        public async Task Refresh()
        {
            if (!AllLanguages.Any())
            {
                AllLanguages = await ReligiousTextLanguageService.GetAsync(new ReligiousTextLanguageFilter() { }, Http);
            }
            // START: Religious Text Version Language Book

            if (!ReligiousTextVersionLanguageBooks.Any() && SelectedReligiousTextVersion != null)
            {
                ReligiousTextVersionLanguageBooks = await ReligiousTextVersionLanguageBookService.GetAsync(
                    new ReligiousTextVersionLanguageBookFilter() { ReligiousTextVersionId = SelectedReligiousTextVersion?.Id }, Http);
            }

            if (ReligiousTextLanguageId != null && SelectedReligiousTextLanguage == null)
            {
                SelectedReligiousTextLanguage = VersionLanguages.FirstOrDefault(x => x.Id == ReligiousTextLanguageId);
            }


            if (SelectedReligiousTextLanguage == null && VersionLanguages.Count() == 1)
            {
                SelectedReligiousTextLanguage = VersionLanguages.FirstOrDefault();
                CleanReadCollection();
                await OnChanged.InvokeAsync(SelectedToBeReadCollection);
            }
            // END: Religious Text Version Language Book

        }


        public void Reset()
        {
            AllLanguages = [];
            ReligiousTextVersionLanguageBooks = [];
            SelectedReligiousTextVersion = null;
            SelectedReligiousTextLanguage = null;
            ReligiousTextLanguageId = null;
        }


        public async Task SelectedReligiousTextLanguageChanged(ReligiousTextLanguage? item)
        {
            SelectedReligiousTextLanguage = item;
            CleanReadCollection();
            await OnChanged.InvokeAsync(SelectedToBeReadCollection);
        }

        internal async Task Load(SelectedToBeReadCollection selectedVersion)
        {
            SelectedToBeReadCollection = selectedVersion;
            Reset();
            SelectedReligiousTextVersion = selectedVersion.SelectedReligiousTextVersion;
            await Refresh();
        }

        public bool GetIsBreadcrumb() { return (
                SelectedReligiousTextVersion != null && 
                VersionLanguages.Count() > 1 && 
                !IsDisplay 
                ); }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? SelectedReligiousTextLanguage!.Name : null; }

    }
}
