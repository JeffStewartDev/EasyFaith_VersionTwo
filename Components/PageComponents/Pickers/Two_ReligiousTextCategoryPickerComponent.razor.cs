using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using EasyFaith_Bootstrap.Components.Service;
using Microsoft.AspNetCore.Components;

namespace EasyFaith_Bootstrap.Components.PageComponents.Pickers
{
    public partial class Two_ReligiousTextCategoryPickerComponent
    {
        [Inject]
        protected HttpClient Http { get; set; }

        // Services
        [Inject]
        private ReligiousTextCategoryService ReligiousTextCategoryService { get; set; }

        // Parameters
        public int? ReligiousTextCategoryId { get; set; }

        [Parameter]
        public EventCallback<SelectedToBeReadCollection> OnChanged { get; set; }

        public bool IsDisplay { get => SelectedReligiousTextCategory == null; }

        // Collections
        public IEnumerable<ReligiousTextCategory> ReligiousTextCategories { get; set; } = [];

        // Selections
        public ReligiousTextType? SelectedReligiousTextType { get; set; }
        public SelectedToBeReadCollection? SelectedToBeReadCollection { get; set; } = default;

        public ReligiousTextCategory? SelectedReligiousTextCategory { get; set; }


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
            SelectedToBeReadCollection.SelectedReligiousTextCategory = SelectedReligiousTextCategory;
            SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            SelectedToBeReadCollection.SelectedReligiousTextBook = null;
        }

        public async Task Refresh()
        {
            // START: Religious Text Categories
            if (!ReligiousTextCategories.Any() && SelectedReligiousTextType != null)
            {
                ReligiousTextCategories = await ReligiousTextCategoryService.GetAsync(
                    new ReligiousTextCategoryFilter() { ReligiousTextTypeId = SelectedReligiousTextType?.Id }, Http);
            }

            if (SelectedReligiousTextCategory == null && ReligiousTextCategoryId != null)
            {
                SelectedReligiousTextCategory = ReligiousTextCategories.FirstOrDefault(x => x.Id == ReligiousTextCategoryId);
            }

            if (SelectedReligiousTextCategory == null && ReligiousTextCategories.Count() == 1)
            {
                SelectedReligiousTextCategory = ReligiousTextCategories.FirstOrDefault();
                CleanReadCollection();
                await OnChanged.InvokeAsync(SelectedToBeReadCollection);
            }
            // END: Religious Text Categories
        }


        public void Reset()
        {
            ReligiousTextCategories = [];
            SelectedReligiousTextType = null;
            SelectedReligiousTextCategory = null;
            ReligiousTextCategoryId = null;
        }

        public async Task SelectedReligiousTextCategoryChanged(ReligiousTextCategory? item)
        {
            SelectedReligiousTextCategory = item;
            CleanReadCollection();
            await OnChanged.InvokeAsync(SelectedToBeReadCollection);
        }

        internal async Task Load(SelectedToBeReadCollection selectedType)
        {
            SelectedToBeReadCollection = selectedType;
            Reset();
            SelectedReligiousTextType = selectedType.SelectedReligiousTextType;
            await Refresh();
        }

        public bool GetIsBreadcrumb()
        {
            bool result = (SelectedReligiousTextType != null && ReligiousTextCategories.Count() > 1 && !IsDisplay);
            return result;
        }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? SelectedReligiousTextCategory!.Name : null; }

    }
}
