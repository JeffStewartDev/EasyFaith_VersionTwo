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

        public bool IsSet { get; set; }
        public bool IsAutoSet { get; set; }
        public bool IsLoading { get; set; }


        // Parameters

        [Parameter]
        public EventCallback OnChanged { get; set; }

        [Parameter]
        public required SelectedToBeReadCollection SelectedToBeReadCollection { get; set; }

        public bool IsDisplay
        {
            get =>
                    SelectedToBeReadCollection.SelectedReligiousTextType != null
                    && ReligiousTextCategories.Count() > 1
                    && SelectedToBeReadCollection.SelectedReligiousTextCategory == null;
        }

        //public int? ReligiousTextCategoryId { get; set; }
        // Collections
        public IEnumerable<ReligiousTextCategory> ReligiousTextCategories { get; set; } = [];

        // Selections
        // public ReligiousTextType? SelectedReligiousTextType { get; set; }

        //public ReligiousTextCategory? SelectedReligiousTextCategory { get; set; }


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
                // START: Religious Text Categories
                if (
                !ReligiousTextCategories.Any()
                &&
                SelectedToBeReadCollection.SelectedReligiousTextType != null
                )
                {
                    ReligiousTextCategories = await ReligiousTextCategoryService.GetAsync(
                        new ReligiousTextCategoryFilter() { ReligiousTextTypeId = SelectedToBeReadCollection.SelectedReligiousTextType.Id }, Http);
                }

                //if (SelectedToBeReadCollection.SelectedReligiousTextCategory == null && ReligiousTextCategoryId != null)
                //{
                //    SelectedToBeReadCollection.SelectedReligiousTextCategory = ReligiousTextCategories.FirstOrDefault(x => x.Id == ReligiousTextCategoryId);
                //}

                if (SelectedToBeReadCollection.SelectedReligiousTextCategory == null && ReligiousTextCategories.Count() == 1)
                {
                    SelectedToBeReadCollection.SelectedReligiousTextCategory = ReligiousTextCategories.FirstOrDefault();
                    // CleanReadCollection();
                    IsSet = SelectedToBeReadCollection.SelectedReligiousTextCategory != null;
                    IsAutoSet = true;
                    StateHasChanged();
                    await OnChanged.InvokeAsync();
                }
                // END: Religious Text Categories
            }
            finally
            {
                IsLoading = false;
            }
        }


        public async void Reset()
        {
            ReligiousTextCategories = [];
            // SelectedReligiousTextType = null;
            SelectedToBeReadCollection.SelectedReligiousTextCategory = null;
            SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
            SelectedToBeReadCollection.SelectedReligiousTextBook = null;
            SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
            //ReligiousTextCategoryId = null;
            IsSet = false;
            await Refresh();
            StateHasChanged();
        }

        public async Task SelectedReligiousTextCategoryChanged(ReligiousTextCategory? item)
        {
            SelectedToBeReadCollection.SelectedReligiousTextCategory = item;
            // CleanReadCollection();
            IsSet = SelectedToBeReadCollection.SelectedReligiousTextCategory != null;
            StateHasChanged();
            await OnChanged.InvokeAsync();
        }

        internal async Task Load()
        {
            Reset();
            //SelectedReligiousTextType = selectedType.SelectedReligiousTextType;
            StateHasChanged();
        }

        public bool GetIsBreadcrumb()
        {
            bool result = (SelectedToBeReadCollection.SelectedReligiousTextType != null && ReligiousTextCategories.Count() > 1 && !IsDisplay);
            return result;
        }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? SelectedToBeReadCollection.SelectedReligiousTextCategory!.Name : null; }

    }
}
