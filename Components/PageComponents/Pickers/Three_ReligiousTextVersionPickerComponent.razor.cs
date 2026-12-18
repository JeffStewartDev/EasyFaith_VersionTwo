using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using EasyFaith_Bootstrap.Components.Service;
using Microsoft.AspNetCore.Components;

namespace EasyFaith_Bootstrap.Components.PageComponents.Pickers
{
    public partial class Three_ReligiousTextVersionPickerComponent
    {
        [Inject]
        protected HttpClient Http { get; set; }

        // Services
        [Inject]
        private ReligiousTextVersionService ReligiousTextVersionService { get; set; } 

        // Parameters
        public int? ReligiousTextVersionId { get; set; }

        [Parameter]
        public EventCallback<SelectedToBeReadCollection> OnChanged { get; set; }

        public bool IsDisplay { get => SelectedReligiousTextVersion == null; }

        // Collections
        public IEnumerable<ReligiousTextVersion> ReligiousTextVersions { get; set; } = [];

        // Selections

        public ReligiousTextCategory? SelectedReligiousTextCategory { get; set; }
        public SelectedToBeReadCollection? SelectedToBeReadCollection { get; set; }
        public ReligiousTextVersion? SelectedReligiousTextVersion { get; set; }


        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await Refresh();

        }

        protected void CleanReadCollection()
        {
            SelectedToBeReadCollection ??= new();
            SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
            SelectedToBeReadCollection.ReligiousTextBookChapterVerses = [];
            SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            //SelectedToBeReadCollection.SelectedReligiousTextType = null;
            //SelectedToBeReadCollection.SelectedReligiousTextCategory = null;
            SelectedToBeReadCollection.SelectedReligiousTextVersion = SelectedReligiousTextVersion;
            SelectedToBeReadCollection.SelectedReligiousTextBook = null;
        }



        public async Task Refresh()
        {
            // START: Religious Text Versions
            if (!ReligiousTextVersions.Any() && SelectedReligiousTextCategory != null)
            {
                ReligiousTextVersions = await ReligiousTextVersionService.GetAsync(
                    new ReligiousTextVersionFilter() { ReligiousTextCategoryId = SelectedReligiousTextCategory?.Id }, Http);
            }

            if (SelectedReligiousTextVersion == null && ReligiousTextVersionId != null)
            {
                SelectedReligiousTextVersion = ReligiousTextVersions.FirstOrDefault(x => x.Id == ReligiousTextVersionId);
            }

            if (SelectedReligiousTextVersion == null && ReligiousTextVersions.Count() == 1)
            {
                SelectedReligiousTextVersion = ReligiousTextVersions.FirstOrDefault();
                CleanReadCollection();
                await OnChanged.InvokeAsync(SelectedToBeReadCollection);
            }
            // END: Religious Text Versions

        }


        public void Reset()
        {
            ReligiousTextVersions = [];
            SelectedReligiousTextCategory = null;
            SelectedReligiousTextVersion = null;
            ReligiousTextVersionId = null;
        }



        public async Task SelectedReligiousTextVersionChanged(ReligiousTextVersion? item)
        {
            SelectedReligiousTextVersion = item;
            CleanReadCollection();
            await OnChanged.InvokeAsync(SelectedToBeReadCollection);
        }

        internal async Task Load(SelectedToBeReadCollection selectedCategory)
        {
            SelectedToBeReadCollection = selectedCategory;
            Reset();
            SelectedReligiousTextCategory = selectedCategory.SelectedReligiousTextCategory;
            await Refresh();
        }

        public bool GetIsBreadcrumb() { 
            bool result = (
                SelectedReligiousTextCategory != null && 
                ReligiousTextVersions.Count() > 1 && 
                !IsDisplay 
                );
            return result;
        }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? SelectedReligiousTextVersion!.Name : null; }

    }
}
