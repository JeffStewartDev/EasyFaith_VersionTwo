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
            get => SelectedToBeReadCollection.SelectedReligiousTextCategory != null
                && ReligiousTextVersions.Count() > 1
                && SelectedToBeReadCollection.SelectedReligiousTextVersion == null;
        }

        // Collections
        public IEnumerable<ReligiousTextVersion> ReligiousTextVersions { get; set; } = [];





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
                // START: Religious Text Versions
                if (!ReligiousTextVersions.Any() && SelectedToBeReadCollection.SelectedReligiousTextCategory != null)
                {
                    ReligiousTextVersions = await ReligiousTextVersionService.GetAsync(
                        new ReligiousTextVersionFilter() { ReligiousTextCategoryId = SelectedToBeReadCollection.SelectedReligiousTextCategory?.Id }, Http);
                }


                if (SelectedToBeReadCollection.SelectedReligiousTextVersion == null && ReligiousTextVersions.Count() == 1)
                {
                    SelectedToBeReadCollection.SelectedReligiousTextVersion = ReligiousTextVersions.FirstOrDefault();
                    IsSet = SelectedToBeReadCollection.SelectedReligiousTextVersion != null;
                    IsAutoSet = true;
                    StateHasChanged();
                    await OnChanged.InvokeAsync();
                }
                // END: Religious Text Versions
            }
            finally
            {
                IsLoading = false;
            }
        }


        public async void Reset()
        {
            ReligiousTextVersions = [];
            SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
            SelectedToBeReadCollection.SelectedReligiousTextBook = null;
            SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
            IsSet = false;
            await Refresh();
            StateHasChanged();
        }



        public async Task SelectedReligiousTextVersionChanged(ReligiousTextVersion? item)
        {
            SelectedToBeReadCollection.SelectedReligiousTextVersion = item;
            IsSet = SelectedToBeReadCollection.SelectedReligiousTextVersion != null;
            StateHasChanged();
            await OnChanged.InvokeAsync();
        }

        internal async Task Load()
        {
            try
            {
                Reset();
            }
            finally
            {
                StateHasChanged();
            }
        }

        public bool GetIsBreadcrumb()
        {
            bool result = (
                ReligiousTextVersions.Count() > 1 &&
                !IsDisplay
                );
            return result;
        }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? SelectedToBeReadCollection.SelectedReligiousTextVersion!.Name : null; }

    }
}
