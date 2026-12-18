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


        // Parameters
        //public int? ReligiousTextVersionId { get; set; }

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

        // Selections

        // public ReligiousTextCategory? SelectedReligiousTextCategory { get; set; }

        //public ReligiousTextVersion? SelectedReligiousTextVersion { get; set; }


        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await Refresh();

        }





        public async Task Refresh()
        {
            // START: Religious Text Versions
            if (!ReligiousTextVersions.Any() && SelectedToBeReadCollection.SelectedReligiousTextCategory != null)
            {
                ReligiousTextVersions = await ReligiousTextVersionService.GetAsync(
                    new ReligiousTextVersionFilter() { ReligiousTextCategoryId = SelectedToBeReadCollection.SelectedReligiousTextCategory?.Id }, Http);
            }

            //if (SelectedToBeReadCollection.SelectedReligiousTextVersion == null && ReligiousTextVersionId != null)
            //{
            //    SelectedToBeReadCollection.SelectedReligiousTextVersion = ReligiousTextVersions.FirstOrDefault(x => x.Id == ReligiousTextVersionId);
            //}

            if (SelectedToBeReadCollection.SelectedReligiousTextVersion == null && ReligiousTextVersions.Count() == 1)
            {
                SelectedToBeReadCollection.SelectedReligiousTextVersion = ReligiousTextVersions.FirstOrDefault();
                // CleanReadCollection();
                IsSet = SelectedToBeReadCollection.SelectedReligiousTextVersion != null;
                StateHasChanged();
                await OnChanged.InvokeAsync();
            }
            // END: Religious Text Versions

        }


        public void Reset()
        {
            ReligiousTextVersions = [];
            //SelectedReligiousTextCategory = null;
            SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            //ReligiousTextVersionId = null;
            IsSet = false;
            StateHasChanged();
        }



        public async Task SelectedReligiousTextVersionChanged(ReligiousTextVersion? item)
        {
            SelectedToBeReadCollection.SelectedReligiousTextVersion = item;
            // CleanReadCollection();
            IsSet = SelectedToBeReadCollection.SelectedReligiousTextVersion != null;
            StateHasChanged();
            await OnChanged.InvokeAsync();
        }

        internal async Task Load()
        {
            try
            {
                Reset();
                // SelectedReligiousTextCategory = selectedCategory.SelectedReligiousTextCategory;
                await Refresh();
            }
            finally
            {
                StateHasChanged();
            }
        }

        public bool GetIsBreadcrumb()
        {
            bool result = (
                // SelectedReligiousTextCategory != null && 
                ReligiousTextVersions.Count() > 1 &&
                !IsDisplay
                );
            return result;
        }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? SelectedToBeReadCollection.SelectedReligiousTextVersion!.Name : null; }

    }
}
