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
        //public int? ReligiousTextTypeId { get; set; }

        [Parameter]
        public EventCallback OnChanged { get; set; }

        public bool IsSet { get; set; }

        public bool IsDisplay { get => SelectedToBeReadCollection?.SelectedReligiousTextType == null; }

        // Collections
        public IEnumerable<ReligiousTextType> ReligiousTextTypes { get; set; } = [];

        // Selections
        //public ReligiousTextType? SelectedReligiousTextType { get; set; }
        public SelectedToBeReadCollection SelectedToBeReadCollection { get; set; } = new();




        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await Refresh();

        }

        //protected async void CleanReadCollection()
        //{
        //    await Refresh();
        //    //SelectedToBeReadCollection ??= new();
        //    //SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
        //    //SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
        //    //SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
        //    ////SelectedToBeReadCollection.SelectedReligiousTextType = SelectedReligiousTextType;
        //    //SelectedToBeReadCollection.SelectedReligiousTextCategory = null;
        //    //SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
        //    //SelectedToBeReadCollection.SelectedReligiousTextBook = null;
        //}


        public async Task Refresh()
        {
            SelectedToBeReadCollection = new();
            // START: Religious Text Types
            if (!ReligiousTextTypes.Any())
            {
                ReligiousTextTypes = await ReligiousTextTypeService.GetAsync(new ReligiousTextTypeFilter() { }, Http);
            }

            //if (SelectedToBeReadCollection.SelectedReligiousTextType == null && ReligiousTextTypeId != null)
            //{
            //    SelectedToBeReadCollection.SelectedReligiousTextType = ReligiousTextTypes.FirstOrDefault(x => x.Id == ReligiousTextTypeId);
            //}

            if (SelectedToBeReadCollection.SelectedReligiousTextType == null && ReligiousTextTypes.Count() == 1)
            {
                SelectedToBeReadCollection.SelectedReligiousTextType = ReligiousTextTypes.FirstOrDefault();
            }
            // END: Religious Text Types
        }

        public void Reset()
        {
            ReligiousTextTypes = [];
            //ReligiousTextTypeId = null;
            SelectedToBeReadCollection.SelectedReligiousTextType = null;
            IsSet = false;
            StateHasChanged();
        }


        public async Task SelectedReligiousTextTypeChanged(ReligiousTextType? item)
        {
            SelectedToBeReadCollection.SelectedReligiousTextType = item;
            await Refresh();
            //// CleanReadCollection();
            IsSet = SelectedToBeReadCollection.SelectedReligiousTextType != null;
            StateHasChanged();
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
        }

        public bool GetIsBreadcrumb() { return !IsDisplay; }

        public string? GetBreadcrumbString() { return GetIsBreadcrumb() ? SelectedToBeReadCollection.SelectedReligiousTextType!.Name : null; }

    }
}
