using EasyFaith_Bootstrap.Components.Model;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace EasyFaith_Bootstrap.Components.PageComponents.Viewer
{
    public partial class VerseDetailComponent : ComponentBase
    {
        [Inject]
        public IJSRuntime? JS { get; set; } = default;

        [Parameter]
        public required ReligiousTextBookChapterVerse Verse { get; set; }

        [Parameter]
        public string FocusId { get; set; } = string.Empty;

        [Parameter]
        public bool IsSpeechSupported { get; set; }

        [Parameter]
        public string? FaithTextString { get; set; }

        public ElementReference DivItem { get; set; }

        [Parameter]
        public EventCallback<VerseDetailComponent> OnSelected { get; set; }

        [Parameter]
        public EventCallback<VerseDetailComponent> OnVerseRead { get; set; }

        [Parameter]
        public EventCallback<VerseDetailComponent> OnSpeakingCancelled { get; set; }


        [Parameter]
        public int VerseSize { get; set; } = 2;

        [Parameter]
        public ReligiousTextLanguage? SelectedReligiousTextLanguage { get; set; }

        [Parameter]
        public bool? CanPrint { get; set; } = false;

        private DotNetObjectReference<VerseDetailComponent>? dotNetHelper;

        public bool IsReading { get; set; } = false;
        public bool IsCopied { get; set; } = false;
        public bool IsSuccessfulRead { get; set; } = true;


        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (firstRender)
            {
                if (JS != null)
                {
                    try
                    {
                        await JS.InvokeVoidAsync("addToVerseCollection", $"{FocusId}",  Verse.Text); // $"{SelectedReligiousTextLanguage?.Code}",
                        //await JS.InvokeVoidAsync("setVoiceLanguage", $"{SelectedReligiousTextLanguage?.Code}"); // $"{SelectedReligiousTextLanguage?.Code}",


                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: [{ex.Message}]");
                    }
                    await SetDotNetHelper();
                }
            }
        }

        protected async Task SetDotNetHelper()
        {
            if (JS != null)
            {
                dotNetHelper = DotNetObjectReference.Create(this);
                try
                {
                    await JS.InvokeVoidAsync("setDotNetHelperVerseDetailComponent", dotNetHelper);

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: [{ex.Message}]");
                }
            }
        }

        protected async void CopyVerseToClipboard()
        {
            if (JS != null)
            {
                try
                {
                    string textToCopy = $"{FaithTextString} Verse {Verse.Number}: {Verse.Text}";
                    try
                    {
                        await JS.InvokeVoidAsync("copyTextToClipboard", textToCopy);

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: [{ex.Message}]");
                    }
                    IsCopied = true;
                    StateHasChanged();
                    await Task.Delay(1500);
                }
                finally
                {
                    IsCopied = false;
                    StateHasChanged();
                }
            }
        }

        public async Task VerseClicked()
        {
            if (!IsSpeechSupported) {
                IsReading = false;
                return; 
            }


            if (await GetIsSpeaking())
            {
                await CancelSpeaking();
                IsReading = false;
                return;
            }


            await OnSelected.InvokeAsync(this);
        }


        public async Task SpeakVerse()
        {
            if (JS != null)
            {
                await SetIsReading(true);
                await SetDotNetHelper();
                try
                {
                    // await JS.InvokeVoidAsync("setVoiceLanguage", $"{SelectedReligiousTextLanguage?.Code}");
                    await JS.InvokeVoidAsync("speakVerse", $"{FocusId}");

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: [{ex.Message}]");
                }
            }
        }


        public async Task CancelSpeaking()
        {
            if (JS != null)
            {
                await SetIsReading(false);
                try
                {
                    await JS.InvokeVoidAsync("cancelSpeaking");

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: [{ex.Message}]");
                }
                await OnSpeakingCancelled.InvokeAsync(this);
            }
        }



        public async Task<bool> GetIsSpeaking()
        {
            if (JS != null)
            {
                try
                {
                    return await JS.InvokeAsync<bool>("getIsSpeaking");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: [{ex.Message}]");
                }
            }
            return false;
        }





        public async Task<bool> GetIsLanguageSupported()
        {
            if (JS != null && SelectedReligiousTextLanguage != null)
            {
                try
                {
                    return await JS.InvokeAsync<bool>("getIsLanguageSupported", SelectedReligiousTextLanguage.Code);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: [{ex.Message}]");
                }
            }
            return false;
        }



        public async Task SetIsReading(bool isReading)
        {
            IsReading = isReading;
            StateHasChanged();
        }

        [JSInvokable]
        public async Task SetOnVerseRead(bool result)
        {
            IsSuccessfulRead = result;
            await SetIsReading(false);
            await OnVerseRead.InvokeAsync(this);
            StateHasChanged();
        }

        [JSInvokable]
        public async Task SpeechOnError(bool result)
        {
            IsSuccessfulRead = result;
            await SetIsReading(false);
            await OnVerseRead.InvokeAsync(this);
            StateHasChanged();
        }

        public void Dispose() => dotNetHelper?.Dispose();

    }
}
