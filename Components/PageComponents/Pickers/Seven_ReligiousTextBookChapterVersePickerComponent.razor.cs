using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using EasyFaith_Bootstrap.Components.Service;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace EasyFaith_Bootstrap.Components.PageComponents.Pickers
{
    public partial class Seven_ReligiousTextBookChapterVersePickerComponent
    {
        [Inject]
        protected HttpClient Http { get; set; }

        // Services
        [Inject]
        private ReligiousTextBookChapterVerseService ReligiousTextBookChapterVerseService { get; set; }

        [Inject]
        public IJSRuntime? JS { get; set; } = default;

        public bool IsSet { get; set; }


        // Parameters
        //public int? ReligiousTextBookChapterVerseId { get; set; }

        //public bool IsDisplay { get; set; } = true;

        [Parameter]
        public EventCallback OnChanged { get; set; }

        [Parameter]
        public required SelectedToBeReadCollection SelectedToBeReadCollection { get; set; }

        // Collections
        public IEnumerable<ReligiousTextBookChapterVerse> ReligiousTextBookChapterVerses { get; set; } = [];

        // Selections

        //public ReligiousTextBookChapter? SelectedReligiousTextBookChapter { get; set; }

        // public List<ReligiousTextBookChapterVerse> SelectedReligiousTextBookChapterVerses { get; set; } = [];

        // public ReligiousTextLanguage? SelectedReligiousTextLanguage { get; set; }

        public bool _loadingVerses = false;



        //protected void CleanReadCollection()
        //{
        //    SelectedToBeReadCollection ??= new();
        //    //SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
        //    SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = SelectedReligiousTextBookChapterVerses;
        //    // SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
        //    //SelectedToBeReadCollection.SelectedReligiousTextType = null;
        //    //SelectedToBeReadCollection.SelectedReligiousTextCategory = null;
        //    //SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
        //    //SelectedToBeReadCollection.SelectedReligiousTextBook = null;
        //}


        protected SelectedToBeReadCollection GetVersesToBeReadCollection() {
            // CleanReadCollection();
            return SelectedToBeReadCollection!;
        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await Refresh();

        }


        public async Task Refresh()
        {
            // START: Religious Text Book Chapter Verse
            if (!ReligiousTextBookChapterVerses.Any() && SelectedToBeReadCollection.SelectedReligiousTextBookChapter != null)
            {
                try
                {
                    _loadingVerses = true;
                    ReligiousTextBookChapterVerses = await ReligiousTextBookChapterVerseService.GetAsync(
                        new ReligiousTextBookChapterVerseFilter() { RtbcId = SelectedToBeReadCollection.SelectedReligiousTextBookChapter.Id }, Http);
                }
                finally
                {
                    _loadingVerses = false;
                }
            }

            //if (SelectedToBeReadCollection.SelectedReligiousTextBookChapter == null && ReligiousTextBookChapterVerseId != null)
            //{
            //    SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses.AddRange(ReligiousTextBookChapterVerses.Where(x => x.Id == ReligiousTextBookChapterVerseId));
            //}
            // END: Religious Text Categories

        }


        public async void ResetAsync()
        {
            IsSet = false;
            ReligiousTextBookChapterVerses = [];
            SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
            await Refresh();
            //SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            //ReligiousTextBookChapterVerseId = null;
            await OnChanged.InvokeAsync();
        }


        public async Task SelectedReligiousTextBookChapterVerseChanged(ReligiousTextBookChapterVerse? item)
        {
            if (item == null)
            {
                SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
                IsSet = false;
                await OnChanged.InvokeAsync();
            }
            else
            if (SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses.Contains(item))
            {
                    SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses.Remove(item);
            }
            else
            {
                    SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses.Add(item);
            }

            StateHasChanged();
        }

        //internal async Task Load()
        //{
        //    ResetAsync();
        //    StateHasChanged();
        //}

        public void SelectAllVerses()
        {
            SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses.Clear();
            SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses.AddRange(ReligiousTextBookChapterVerses);
        }
        public void ResetSelections()
        {
            SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses.Clear();
        }

        public async Task DeploySelectedVersesAsync()
        {
            IsSet = SelectedToBeReadCollection.SelectedReligiousTextBookChapter != null
                &&
                SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses != null;
            await OnChanged.InvokeAsync();
        }

        public bool GetIsBreadcrumb() { return (SelectedToBeReadCollection.SelectedReligiousTextBookChapter != null && IsSet); }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? "Verses" : null; }

    }
}
