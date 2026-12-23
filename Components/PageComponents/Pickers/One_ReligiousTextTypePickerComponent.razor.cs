using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using EasyFaith_Bootstrap.Components.Service;
using Microsoft.AspNetCore.Components;

namespace EasyFaith_Bootstrap.Components.PageComponents.Pickers
{
    public partial class One_ReligiousTextTypePickerComponent
    {
        [Inject]
        protected HttpClient Http { get; set; }

        // Services
        [Inject]
        private ReligiousTextTypeService ReligiousTextTypeService { get; set; }


        [Parameter]
        public EventCallback OnChanged { get; set; }

        public bool IsSet { get; set; }

        public bool IsDisplay { get => SelectedToBeReadCollection?.SelectedReligiousTextType == null; }

        // Collections
        public IEnumerable<ReligiousTextType> ReligiousTextTypes { get; set; } = [];

        // Selections
        public SelectedToBeReadCollection SelectedToBeReadCollection { get; set; } = new();




        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await Refresh();

        }



        public async Task Refresh()
        {
            // START: Religious Text Types
            if (!ReligiousTextTypes.Any())
            {
                ReligiousTextTypes = await ReligiousTextTypeService.GetAsync(new ReligiousTextTypeFilter() { }, Http);
            }

            if (SelectedToBeReadCollection.SelectedReligiousTextType == null && ReligiousTextTypes.Count() == 1)
            {
                SelectedToBeReadCollection.SelectedReligiousTextType = ReligiousTextTypes.FirstOrDefault();
            }
            // END: Religious Text Types
        }

        public async void Reset()
        {
            ReligiousTextTypes = [];
            SelectedToBeReadCollection = new();
            IsSet = false;
            await Refresh();
            StateHasChanged();
        }


        public async Task SelectedReligiousTextTypeChanged(ReligiousTextType? item)
        {
            SelectedToBeReadCollection.SelectedReligiousTextType = item;
            IsSet = SelectedToBeReadCollection.SelectedReligiousTextType != null;
            if (IsSet)
            {
                try
                {
                    await OnChanged.InvokeAsync();
                }
                finally
                {
                    StateHasChanged();
                }
            }
            else
            {
                Reset();
            }
        }

        public bool GetIsBreadcrumb() { return !IsDisplay; }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? SelectedToBeReadCollection.SelectedReligiousTextType!.Name : null; }

    }
}
