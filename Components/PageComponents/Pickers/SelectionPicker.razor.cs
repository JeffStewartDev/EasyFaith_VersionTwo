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
        protected Two_ReligiousTextCategoryPickerComponent? TwoComponent;
        protected Three_ReligiousTextVersionPickerComponent? ThreeComponent;
        protected Four_ReligiousTextLanguagePickerComponent? FourComponent;
        protected Five_ReligiousTextBookPickerComponent? FiveComponent;
        protected Six_ReligiousTextBookChapterPickerComponent? SixComponent;
        protected Seven_ReligiousTextBookChapterVersePickerComponent? SevenComponent;

        private string pageTitle { get => $"Easy Faith {(string.IsNullOrWhiteSpace(OneComponent.SelectedToBeReadCollection.ToString()) ? string.Empty : $"[{OneComponent.SelectedToBeReadCollection}]")}"; } 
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
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: [{ex.Message}]");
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
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: [{ex.Message}]");
                }
                try
                {
                    await JS.InvokeVoidAsync("setUpGameDiv");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: [{ex.Message}]");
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
            // await TwoComponent.Load();
            //if (TwoComponent?.IsSet ?? false)
            //{
            //    TwoComponent.Reset();
            //}
            // StateHasChanged();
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
            // await ThreeComponent.Load();
            //if (ThreeComponent?.IsSet ?? false)
            //{
            //    ThreeComponent.Reset();
            //}
            // StateHasChanged();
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
            // await FourComponent.Load();
            //if (FourComponent?.IsSet ?? false)
            //{
            //    FourComponent.Reset();
            //}
            // StateHasChanged();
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

            // if (OneComponent.SelectedToBeReadCollection.SelectedReligiousTextVersion != null)
            // await FiveComponent.Load();

            //if (FiveComponent?.IsSet ?? false)
            //{
            //    FiveComponent.Reset();
            //}
             StateHasChanged();
        }

        protected async Task Five_Book_Changed()
        {
            // SelectedChapter = null;
            // SixComponent.Reset();
            // SevenComponent.ResetAsync();
            // SelectedBook = item.SelectedReligiousTextBook;
            //if (OneComponent.SelectedToBeReadCollection.SelectedReligiousTextVersion != null 
            //    && OneComponent.SelectedToBeReadCollection.SelectedReligiousTextLanguage != null)
            //     await SixComponent.Load();
            //if (SixComponent?.IsSet ?? false)
            //{
            //    SixComponent.Reset();
            //}
            // StateHasChanged();
            StateHasChanged();
        }

        protected async Task Six_Chapter_Changed()
        {
            // SevenComponent.ResetAsync();
            // SelectedChapter = item.SelectedReligiousTextBookChapter;
            // await SevenComponent.Load();
            //if (SevenComponent?.IsSet ?? false)
            //{
            //    SevenComponent.ResetAsync();
            //}
            // StateHasChanged();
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
            // StateHasChanged();
        }

        protected string GetNavComponentActiveCss(int index)
        {
            bool result = true;
            switch (index)
            {
                case 1:
                    result = (OneComponent?.IsSet ?? false) && !(TwoComponent?.IsSet ?? false) && !(ThreeComponent?.IsSet ?? false) && !(FourComponent?.IsSet ?? false) && !(FiveComponent?.IsSet ?? false) && !(SixComponent?.IsSet ?? false) && !(SevenComponent?.IsSet ?? false);
                    break;
                case 2:
                    result = (TwoComponent?.IsSet ?? false) && !(ThreeComponent?.IsSet ?? false) && !(FourComponent?.IsSet ?? false) && !(FiveComponent?.IsSet ?? false) && !(SixComponent?.IsSet ?? false) && !(SevenComponent?.IsSet ?? false);
                    break;
                case 3:
                    result = (ThreeComponent?.IsSet ?? false) && !(FourComponent?.IsSet ?? false) && !(FiveComponent?.IsSet ?? false) && !(SixComponent?.IsSet ?? false) && !(SevenComponent?.IsSet ?? false);
                    break;
                case 4:
                    result = (FourComponent?.IsSet ?? false) && !(FiveComponent?.IsSet ?? false) && !(SixComponent?.IsSet ?? false) && !(SevenComponent?.IsSet ?? false);
                    break;
                case 5:
                    result = (FiveComponent?.IsSet ?? false) && !(SixComponent?.IsSet ?? false) && !(SevenComponent?.IsSet ?? false);
                    break;
                case 6:
                    result = (SixComponent?.IsSet ?? false) && !(SevenComponent?.IsSet ?? false);
                    break;
                case 7:
                    result = (SevenComponent?.IsSet ?? false);
                    break;
                default:
                    result = false;
                    break;
            }
            return result ? " active " : string.Empty;
        }


        private async void OneComponentBreadcrumbClicked()
        {
            if (TwoComponent != null)
            {
                TwoComponent = null;
            }
            if (ThreeComponent != null)
            {
                ThreeComponent = null;
            }
            if (FourComponent != null)
            {
                FourComponent = null;
            }
            if (FiveComponent != null)
            {
                FiveComponent = null;
            }
            if (SixComponent != null)
            {
                SixComponent = null;
            }
            if (SevenComponent != null)
            {
                SevenComponent = null;
            }

            // 1
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextType = null;
            // 2
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextCategory = null;
            // 3
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            // 4
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
            // 5
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBook = null;
            // 6
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            // 7
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
            //OneComponent.IsSet = false;

            OneComponent.Reset();
            ViewerComponent?.ResetVerseList();
            // StateHasChanged();
        }
        private async void TwoComponentBreadcrumbClicked()
        {
            //if (TwoComponent != null)
            //{
            //    TwoComponent = null;
            //}
            if (ThreeComponent != null)
            {
                ThreeComponent = null;
            }
            if (FourComponent != null)
            {
                FourComponent = null;
            }
            if (FiveComponent != null)
            {
                FiveComponent = null;
            }
            if (SixComponent != null)
            {
                SixComponent = null;
            }
            if (SevenComponent != null)
            {
                SevenComponent = null;
            }

            // 2
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextCategory = null;
            // 3
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            // 4
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
            // 5
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBook = null;
            // 6
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            // 7
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
            TwoComponent?.IsSet = false;

            ViewerComponent?.ResetVerseList();


            if (TwoComponent != null)
            {
                await TwoComponent.Refresh();
            }

            // StateHasChanged();
        }
        private async void ThreeComponentBreadcrumbClicked()
        {
            //if (TwoComponent != null)
            //{
            //    TwoComponent = null;
            //}
            //if (ThreeComponent != null)
            //{
            //    ThreeComponent = null;
            //}
            if (FourComponent != null)
            {
                FourComponent = null;
            }
            if (FiveComponent != null)
            {
                FiveComponent = null;
            }
            if (SixComponent != null)
            {
                SixComponent = null;
            }
            if (SevenComponent != null)
            {
                SevenComponent = null;
            }

            // 3
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextVersion = null;
            // 4
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
            // 5
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBook = null;
            // 6
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            // 7
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
            ThreeComponent?.IsSet = false;

            ViewerComponent?.ResetVerseList();

            if (ThreeComponent != null)
            {
                await ThreeComponent.Refresh();
            }

            // StateHasChanged();
        }
        private async void FourComponentBreadcrumbClicked()
        {
            //if (ThreeComponent != null)
            //{
            //    ThreeComponent = null;
            //}
            //if (FourComponent != null)
            //{
            //    FourComponent = null;
            //}
            if (FiveComponent != null)
            {
                FiveComponent = null;
            }
            if (SixComponent != null)
            {
                SixComponent = null;
            }
            if (SevenComponent != null)
            {
                SevenComponent = null;
            }

            // 4
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextLanguage = null;
            // 5
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBook = null;
            // 6
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            // 7
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
            FourComponent?.IsSet = false;


            ViewerComponent?.ResetVerseList();

            if (FourComponent != null)
            {
                await FourComponent.Refresh();
            }

            // StateHasChanged();
        }
        private async void FiveComponentBreadcrumbClicked()
        {
            if (SixComponent != null)
            {
                SixComponent = null;
            }
            if (SevenComponent != null)
            {
                SevenComponent = null;
            }


            // 5
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBook = null;
            // 6
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            // 7
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
            FiveComponent?.IsSet = false;


            ViewerComponent?.ResetVerseList();

            if (FiveComponent != null)
            {
                await FiveComponent.Refresh();
            }

            // StateHasChanged();
        }
        private async void SixComponentBreadcrumbClicked()
        {
            if (SevenComponent != null)
            {
                SevenComponent = null;
            }

            // 6
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBookChapter = null;
            // 7
            OneComponent.SelectedToBeReadCollection.SelectedReligiousTextBookChapterVerses = [];
            SixComponent?.IsSet = false;


            ViewerComponent?.ResetVerseList();

            if (SixComponent != null)
            {
                await SixComponent.Refresh();
            }

            // StateHasChanged();
        }
        private async void SevenComponentBreadcrumbClicked()
        {
            SevenComponent?.ResetAsync();
            // StateHasChanged();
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
