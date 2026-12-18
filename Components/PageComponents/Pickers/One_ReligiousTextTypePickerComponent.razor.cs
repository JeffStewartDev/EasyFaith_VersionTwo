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

        // Parameters
        public int? ReligiousTextTypeId { get; set; }

        [Parameter]
        public EventCallback<SelectedToBeReadCollection> OnChanged { get; set; }

        public bool IsDisplay { get => SelectedReligiousTextType == null; }

        // Collections
        public IEnumerable<ReligiousTextType> ReligiousTextTypes { get; set; } = [];

        // Selections
        public ReligiousTextType? SelectedReligiousTextType { get; set; }
        public SelectedToBeReadCollection? SelectedToBeReadCollection { get; set; }




        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await Refresh();

        }

        protected async void CleanReadCollection()
        {
            await Refresh();
            SelectedToBeReadCollection ??= new();
            SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
            SelectedToBeReadCollection.ReligiousTextBookChapterVerses = [];
            SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            SelectedToBeReadCollection.SelectedReligiousTextType = SelectedReligiousTextType;
            SelectedToBeReadCollection.SelectedReligiousTextCategory = null;
            SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            SelectedToBeReadCollection.SelectedReligiousTextBook = null;
        }


        public async Task Refresh()
        {
            // START: Religious Text Types
            if (!ReligiousTextTypes.Any())
            {
                ReligiousTextTypes = await ReligiousTextTypeService.GetAsync(new ReligiousTextTypeFilter() { }, Http);
            }

            if (SelectedReligiousTextType == null && ReligiousTextTypeId != null)
            {
                SelectedReligiousTextType = ReligiousTextTypes.FirstOrDefault(x => x.Id == ReligiousTextTypeId);
            }

            if (SelectedReligiousTextType == null && ReligiousTextTypes.Count() == 1)
            {
                SelectedReligiousTextType = ReligiousTextTypes.FirstOrDefault();
            }
            // END: Religious Text Types
        }

        public void Reset()
        {
            ReligiousTextTypes = [];
            ReligiousTextTypeId = null;
            SelectedReligiousTextType = null;
        }


        public async Task SelectedReligiousTextTypeChanged(ReligiousTextType? item)
        {
            SelectedReligiousTextType = item;
            CleanReadCollection();
            await OnChanged.InvokeAsync(SelectedToBeReadCollection);
        }

        public bool GetIsBreadcrumb() { return !IsDisplay; }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? SelectedReligiousTextType!.Name : null; }

    }
}
