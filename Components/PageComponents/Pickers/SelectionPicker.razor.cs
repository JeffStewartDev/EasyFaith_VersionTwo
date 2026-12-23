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

        public VersesViewerComponent? ViewerComponent { get; set; }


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
        }

        protected async Task Two_Category_Changed()
        {
        }

        protected async Task Three_Version_Changed()
        {
        }

        protected async Task Four_Language_Changed()
        {
             StateHasChanged();
        }

        protected async Task Five_Book_Changed()
        {
            StateHasChanged();
        }

        protected async Task Six_Chapter_Changed()
        {
            StateHasChanged();
        }

        protected async Task Seven_Verse_Changed()
        {
            try
            {
                if (ViewerComponent != null)
                {
                    ViewerComponent.IsDotNetHelperSet = false;
                    await ViewerComponent.DisplayVerses();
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

            OneComponent.Reset();
            ViewerComponent?.ResetVerseList();
        }
        private async void TwoComponentBreadcrumbClicked()
        {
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

        }
        private async void ThreeComponentBreadcrumbClicked()
        {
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

        }
        private async void FourComponentBreadcrumbClicked()
        {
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

        }
        private async void SevenComponentBreadcrumbClicked()
        {
            SevenComponent?.ResetAsync();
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
