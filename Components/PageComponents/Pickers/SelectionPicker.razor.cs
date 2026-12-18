using EasyFaith_Bootstrap.Components.Model;
using EasyFaith_Bootstrap.Components.PageComponents.Viewer;
using EasyFaith_Bootstrap.Components.PageComponents.Pickers;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace EasyFaith_Bootstrap.Components.PageComponents.Pickers
{
    public partial class SelectionPicker : ComponentBase
    {
        [Inject]
        public IJSRuntime? JS { get; set; } = default;

        public bool IsSet { get; set; }

        //public ReligiousTextType? SelectedType { get; set; }
        //public ReligiousTextCategory? SelectedCategory { get; set; }
        //public ReligiousTextVersion? SelectedVersion { get; set; }
        //public ReligiousTextLanguage? SelectedLanguage { get; set; }
        //public ReligiousTextBook? SelectedBook { get; set; }
        //public ReligiousTextBookChapter? SelectedChapter { get; set; }
        public VersesViewerComponent? ViewerComponent { get; set; }
        //public IEnumerable<ReligiousTextBookChapterVerse>? SelectedVerses { get; set; }


        protected One_ReligiousTextTypePickerComponent OneComponent = new();
        protected Two_ReligiousTextCategoryPickerComponent TwoComponent;
        protected Three_ReligiousTextVersionPickerComponent ThreeComponent;
        protected Four_ReligiousTextLanguagePickerComponent FourComponent;
        protected Five_ReligiousTextBookPickerComponent FiveComponent;
        protected Six_ReligiousTextBookChapterPickerComponent SixComponent;
        protected Seven_ReligiousTextBookChapterVersePickerComponent SevenComponent;

        private string pageTitle = "Home";
        private bool isGameVisible;

        private DotNetObjectReference<SelectionPicker>? dotNetHelper;
        protected async Task SetDotNetHelper()
        {
            if (JS != null)
            {
                dotNetHelper = DotNetObjectReference.Create(this);
                try
                {
                    await JS.InvokeVoidAsync("setDotNetHelperSelector", dotNetHelper);
                }
                catch (Exception)
                {
                }
            }
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (firstRender && JS != null)
            {
                try
                {
                    await JS.InvokeVoidAsync("setUpButtons");
                }
                catch (Exception)
                {
                }
                try
                {
                    await JS.InvokeVoidAsync("setUpGameDiv");
                }
                catch (Exception)
                {
                }
                await SetDotNetHelper();
            }
        }

        protected async Task One_Type_Changed()
        {
            //SelectedCategory = null;
            //SelectedVersion = null;
            //SelectedLanguage = null;
            //SelectedBook = null;
            //SelectedChapter = null;
            //TwoComponent.Reset();
            //ThreeComponent.Reset();
            //FourComponent.Reset();
            //FiveComponent.Reset();
            //SixComponent.Reset();
            //SevenComponent.ResetAsync();
            //SelectedType = item.SelectedReligiousTextType;
            await TwoComponent.Load();
            StateHasChanged();
        }

        protected async Task Two_Category_Changed()
        {
            //SelectedVersion = null;
            //SelectedLanguage = null;
            //SelectedBook = null;
            //SelectedChapter = null;
            //ThreeComponent.Reset();
            //FourComponent.Reset();
            //FiveComponent.Reset();
            //SixComponent.Reset();
            //SevenComponent.ResetAsync();
            //SelectedCategory = item.SelectedReligiousTextCategory;
            await ThreeComponent.Load();
            StateHasChanged();
        }

        protected async Task Three_Version_Changed()
        {
            //SelectedLanguage = null;
            //SelectedBook = null;
            //SelectedChapter = null;
            //FourComponent.Reset();
            //FiveComponent.Reset();
            //SixComponent.Reset();
            //SevenComponent.ResetAsync();
            //SelectedVersion = item.SelectedReligiousTextVersion;
            await FourComponent.Load();
            StateHasChanged();
        }

        protected async Task Four_Language_Changed()
        {
            //SelectedBook = null;
            //SelectedChapter = null;
            //FiveComponent.Reset();
            //SixComponent.Reset();
            //SevenComponent.ResetAsync();
            //SelectedLanguage = item.SelectedReligiousTextLanguage;
            // SevenComponent.SelectedToBeReadCollection.SelectedReligiousTextLanguage = item.SelectedReligiousTextLanguage;

            if (OneComponent.SelectedToBeReadCollection.SelectedReligiousTextVersion != null)
                await FiveComponent.Load();
        }

        protected async Task Five_Book_Changed()
        {
            // SelectedChapter = null;
            // SixComponent.Reset();
            // SevenComponent.ResetAsync();
            // SelectedBook = item.SelectedReligiousTextBook;
            if (OneComponent.SelectedToBeReadCollection.SelectedReligiousTextVersion != null 
                && OneComponent.SelectedToBeReadCollection.SelectedReligiousTextLanguage != null)
                 await SixComponent.Load();
            StateHasChanged();
        }

        protected async Task Six_Chapter_Changed()
        {
            // SevenComponent.ResetAsync();
            // SelectedChapter = item.SelectedReligiousTextBookChapter;
            await SevenComponent.Load();
            StateHasChanged();
        }

        protected async Task Seven_Verse_Changed()
        {
            try
            {
                //SelectedVerses = item.SelectedReligiousTextBookChapterVerses;
                if (ViewerComponent != null)
                {
                    ViewerComponent.IsDotNetHelperSet = false;
                    await ViewerComponent.DisplayVerses();
                }
            }
            catch (Exception)
            {

            }
            StateHasChanged();
        }

        protected string GetNavComponentActiveCss(int index)
        {
            bool result = true;
            switch (index)
            {
                case 1:
                    result = OneComponent.GetIsBreadcrumb() && !TwoComponent.GetIsBreadcrumb() && !ThreeComponent.GetIsBreadcrumb() && !FourComponent.GetIsBreadcrumb() && !FiveComponent.GetIsBreadcrumb() && !SixComponent.GetIsBreadcrumb() && !SevenComponent.GetIsBreadcrumb();
                    break;
                case 2:
                    result = TwoComponent.GetIsBreadcrumb() && !ThreeComponent.GetIsBreadcrumb() && !FourComponent.GetIsBreadcrumb() && !FiveComponent.GetIsBreadcrumb() && !SixComponent.GetIsBreadcrumb() && !SevenComponent.GetIsBreadcrumb();
                    break;
                case 3:
                    result = ThreeComponent.GetIsBreadcrumb() && !FourComponent.GetIsBreadcrumb() && !FiveComponent.GetIsBreadcrumb() && !SixComponent.GetIsBreadcrumb() && !SevenComponent.GetIsBreadcrumb();
                    break;
                case 4:
                    result = FourComponent.GetIsBreadcrumb() && !FiveComponent.GetIsBreadcrumb() && !SixComponent.GetIsBreadcrumb() && !SevenComponent.GetIsBreadcrumb();
                    break;
                case 5:
                    result = FiveComponent.GetIsBreadcrumb() && !SixComponent.GetIsBreadcrumb() && !SevenComponent.GetIsBreadcrumb();
                    break;
                case 6:
                    result = SixComponent.GetIsBreadcrumb() && !SevenComponent.GetIsBreadcrumb();
                    break;
                case 7:
                    result = SevenComponent.GetIsBreadcrumb();
                    break;
                default:
                    result = false;
                    break;
            }
            return result ? " active " : string.Empty;
        }


        [JSInvokable]
        public async Task SetOnModalChange(bool isVisible)
        {
            isGameVisible = isVisible;
            StateHasChanged();
        }

        public void Dispose() => dotNetHelper?.Dispose();

    }
}
