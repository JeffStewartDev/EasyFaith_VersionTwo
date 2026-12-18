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
        public ReligiousTextType? SelectedType { get; set; }
        public ReligiousTextCategory? SelectedCategory { get; set; }
        public ReligiousTextVersion? SelectedVersion { get; set; }
        public ReligiousTextLanguage? SelectedLanguage { get; set; }
        public ReligiousTextBook? SelectedBook { get; set; }
        public ReligiousTextBookChapter? SelectedChapter { get; set; }
        public VersesViewerComponent? ViewerComponent { get; set; }
        public IEnumerable<ReligiousTextBookChapterVerse>? SelectedVerses { get; set; }


        protected One_ReligiousTextTypePickerComponent OneComponent = new();
        protected Two_ReligiousTextCategoryPickerComponent TwoComponent = new();
        protected Three_ReligiousTextVersionPickerComponent ThreeComponent = new();
        protected Four_ReligiousTextLanguagePickerComponent FourComponent = new();
        protected Five_ReligiousTextBookPickerComponent FiveComponent = new();
        protected Six_ReligiousTextBookChapterPickerComponent SixComponent = new();
        protected Seven_ReligiousTextBookChapterVersePickerComponent SevenComponent = new();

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

        protected async Task One_Type_Changed(SelectedToBeReadCollection item)
        {
            SelectedCategory = null;
            SelectedVersion = null;
            SelectedLanguage = null;
            SelectedBook = null;
            SelectedChapter = null;
            TwoComponent.Reset();
            ThreeComponent.Reset();
            FourComponent.Reset();
            FiveComponent.Reset();
            SixComponent.Reset();
            SevenComponent.ResetAsync();
            SelectedType = item.SelectedReligiousTextType;
            await TwoComponent.Load(item);
            StateHasChanged();
        }

        protected async Task Two_Category_Changed(SelectedToBeReadCollection item)
        {
            SelectedVersion = null;
            SelectedLanguage = null;
            SelectedBook = null;
            SelectedChapter = null;
            ThreeComponent.Reset();
            FourComponent.Reset();
            FiveComponent.Reset();
            SixComponent.Reset();
            SevenComponent.ResetAsync();
            SelectedCategory = item.SelectedReligiousTextCategory;
            await ThreeComponent.Load(item);
        }

        protected async Task Three_Version_Changed(SelectedToBeReadCollection item)
        {
            SelectedLanguage = null;
            SelectedBook = null;
            SelectedChapter = null;
            FourComponent.Reset();
            FiveComponent.Reset();
            SixComponent.Reset();
            SevenComponent.ResetAsync();
            SelectedVersion = item.SelectedReligiousTextVersion;
            await FourComponent.Load(item);
        }

        protected async Task Four_Language_Changed(SelectedToBeReadCollection item)
        {
            SelectedBook = null;
            SelectedChapter = null;
            FiveComponent.Reset();
            SixComponent.Reset();
            SevenComponent.ResetAsync();
            SelectedLanguage = item.SelectedReligiousTextLanguage;
            SevenComponent.SelectedReligiousTextLanguage = item.SelectedReligiousTextLanguage;

            if (SelectedVersion != null)
                await FiveComponent.Load(item);
        }

        protected async Task Five_Book_Changed(SelectedToBeReadCollection item)
        {
            SelectedChapter = null;
            SixComponent.Reset();
            SevenComponent.ResetAsync();
            SelectedBook = item.SelectedReligiousTextBook;
            if (SelectedVersion != null && SelectedLanguage != null)
                await SixComponent.Load(item);
        }

        protected async Task Six_Chapter_Changed(SelectedToBeReadCollection item)
        {
            SevenComponent.ResetAsync();
            SelectedChapter = item.SelectedReligiousTextBookChapter;
            await SevenComponent.Load(item);
        }

        protected async Task Seven_Verse_Changed(SelectedToBeReadCollection item)
        {
            try
            {
                SelectedVerses = item.ReligiousTextBookChapterVerses;
                if (ViewerComponent != null)
                {
                    ViewerComponent.IsDotNetHelperSet = false;
                    await ViewerComponent.DisplayVerses(item);
                }
            }
            catch (Exception)
            {

            }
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
