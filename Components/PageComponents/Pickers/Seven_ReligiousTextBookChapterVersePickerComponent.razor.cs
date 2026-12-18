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

        // Parameters
        public int? ReligiousTextBookChapterVerseId { get; set; }

        public bool IsDisplay { get; set; } = true;

        [Parameter]
        public EventCallback<SelectedToBeReadCollection> OnChanged { get; set; }

        // Collections
        public IEnumerable<ReligiousTextBookChapterVerse> ReligiousTextBookChapterVerses { get; set; } = [];

        // Selections

        public ReligiousTextBookChapter? SelectedReligiousTextBookChapter { get; set; }

        public List<ReligiousTextBookChapterVerse> SelectedReligiousTextBookChapterVerses { get; set; } = [];

        public ReligiousTextLanguage? SelectedReligiousTextLanguage { get; set; }
        public SelectedToBeReadCollection? SelectedToBeReadCollection { get; set; }

        public bool _loadingVerses = false;



        protected void CleanReadCollection()
        {
            SelectedToBeReadCollection ??= new();
            //SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
            SelectedToBeReadCollection.ReligiousTextBookChapterVerses = SelectedReligiousTextBookChapterVerses;
            // SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            //SelectedToBeReadCollection.SelectedReligiousTextType = null;
            //SelectedToBeReadCollection.SelectedReligiousTextCategory = null;
            //SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            //SelectedToBeReadCollection.SelectedReligiousTextBook = null;
        }


        protected SelectedToBeReadCollection GetVersesToBeReadCollection() {
            CleanReadCollection();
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
            if (!ReligiousTextBookChapterVerses.Any() && SelectedReligiousTextBookChapter != null)
            {
                try
                {
                    _loadingVerses = true;
                    ReligiousTextBookChapterVerses = await ReligiousTextBookChapterVerseService.GetAsync(
                        new ReligiousTextBookChapterVerseFilter() { RtbcId = SelectedReligiousTextBookChapter.Id }, Http);
                }
                finally
                {
                    _loadingVerses = false;
                }
            }

            if (SelectedReligiousTextBookChapter == null && ReligiousTextBookChapterVerseId != null)
            {
                SelectedReligiousTextBookChapterVerses.AddRange(ReligiousTextBookChapterVerses.Where(x => x.Id == ReligiousTextBookChapterVerseId));
            }
            // END: Religious Text Categories

        }


        public async void ResetAsync()
        {
            IsDisplay = true;
            ReligiousTextBookChapterVerses = [];
            SelectedReligiousTextBookChapterVerses = [];
            SelectedReligiousTextBookChapter = null;
            ReligiousTextBookChapterVerseId = null;
            await OnChanged.InvokeAsync(GetVersesToBeReadCollection());
        }


        public async Task SelectedReligiousTextBookChapterVerseChanged(ReligiousTextBookChapterVerse? item)
        {
            if (item == null)
            {
                SelectedReligiousTextBookChapterVerses = [];
                await OnChanged.InvokeAsync(GetVersesToBeReadCollection());
                IsDisplay = true;
            }
            else
            if (SelectedReligiousTextBookChapterVerses.Contains(item))
            {
                SelectedReligiousTextBookChapterVerses.Remove(item);
            }
            else
            {
                SelectedReligiousTextBookChapterVerses.Add(item);
            }

        }

        internal async Task Load(SelectedToBeReadCollection selectedChapter)
        {
            SelectedToBeReadCollection = selectedChapter;
            ResetAsync();
            SelectedReligiousTextBookChapter = selectedChapter.SelectedReligiousTextBookChapter;
            await Refresh();
        }

        public void SelectAllVerses()
        {
            SelectedReligiousTextBookChapterVerses.Clear();
            SelectedReligiousTextBookChapterVerses.AddRange(ReligiousTextBookChapterVerses);
        }
        public void ResetSelections()
        {
            SelectedReligiousTextBookChapterVerses.Clear();
        }

        public async Task DeploySelectedVersesAsync()
        {
            IsDisplay = false;
            await OnChanged.InvokeAsync(GetVersesToBeReadCollection());
        }

        public bool GetIsBreadcrumb() { return (SelectedReligiousTextBookChapter != null && !IsDisplay); }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? "Verses" : null; }

    }
}
