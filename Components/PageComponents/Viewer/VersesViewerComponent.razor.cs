using EasyFaith_Bootstrap.Components.Model;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace EasyFaith_Bootstrap.Components.PageComponents.Viewer
{
    public partial class VersesViewerComponent
    {
        [Inject]
        public IJSRuntime? JS { get; set; } = default;

        [Parameter]
        public required SelectedToBeReadCollection? SelectedToBeReadCollection { get; set; }

        private List<VerseDetailComponent> DetailItems = [];
        private List<VerseDetailComponent> TempDetailItems = [];
        private VerseDetailComponent? CurrentlyReadDetailItem;
        public IEnumerable<ReligiousTextBookChapterVerse> Verses { get; set; } = [];

        public VerseDetailComponent? SelectedDetailItem
        {
            private get => null; // Always null. Only used for setting.
            set
            {
                if (value != null)
                {
                    DetailItems.Add(value);
                }
            }
        }

        public ReligiousTextLanguage? SelectedReligiousTextLanguage { get => SelectedToBeReadCollection?.SelectedReligiousTextLanguage; }
        public string SelectedLanguageString { get => SelectedReligiousTextLanguage?.Code ?? string.Empty; }
        private DotNetObjectReference<VersesViewerComponent>? dotNetHelperVersesViewer;
        public bool? IsSpeechSupported { get; set; }


        public bool IsReadingAll { get; set; }

        public int RangeValue { get; set; } = 2;

        public int TextSizeValue
        {
            get
            {
                return 7 - Math.Min(Math.Max(RangeValue, 1), 6);
            }
        }

        public bool IsDotNetHelperSet { get; set; } = false;
        public SpeechVoiceItem? SelectedSpeechVoiceItem { get; set; }
        public List<SpeechVoiceItem> AllVoices { get; set; } = [];

        private const string DefaultErrorMessage = "Speech failed. Selected voice is only available online. Are you online?";
        private string ErrorMessage = DefaultErrorMessage;

        private bool? CanPrint;


        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (firstRender)
            {
                await SetAllVoices();
            }
        }
        protected async Task SetDotNetHelper()
        {
            if (JS != null)
            {
                dotNetHelperVersesViewer = DotNetObjectReference.Create(this);
                try
                {
                    await JS.InvokeVoidAsync("setDotNetHelperVerseViewerComponent", dotNetHelperVersesViewer, RangeValue);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: [{ex.Message}]");
                }
            }
        }

        public async Task<bool> GetIsLanguageSupported()
        {
            if (JS != null && SelectedReligiousTextLanguage != null)
            {
                try
                {
                    SelectedSpeechVoiceItem = await JS.InvokeAsync<SpeechVoiceItem>("getSelectedLanguageVoice", SelectedReligiousTextLanguage.Code);
                    // SelectedSpeechVoiceItem = await JS.InvokeAsync<SpeechVoiceItem>("getIsLanguageSupported", SelectedReligiousTextLanguage.Code);
                    return !string.IsNullOrWhiteSpace(SelectedSpeechVoiceItem?.lang);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: [{ex.Message}]");
                }
            }
            return false;
        }

        public async Task SetAllVoices()
        {
            if (JS != null)
            {
                try
                {
                    AllVoices = (await JS.InvokeAsync<List<SpeechVoiceItem>>("getAllVoices")) ?? [];
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: [{ex.Message}]");
                }
            }
        }




        public async Task DisplayVerses()
        {
            // SelectedToBeReadCollection = item;
            if (CurrentlyReadDetailItem != null && (await CurrentlyReadDetailItem.GetIsSpeaking()))
            {
                await CurrentlyReadDetailItem.CancelSpeaking();
            }
            ResetVerseList();
            IsSpeechSupported = await GetIsLanguageSupported();
            if (IsSpeechSupported ?? false)
            {
                try
                {
                    // Note: JS is checked in the GetIsLanguageSupported() call.
                    await JS!.InvokeVoidAsync("setVoiceLanguage", $"{SelectedReligiousTextLanguage?.Code}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: [{ex.Message}]");
                }
            }
            Verses = SelectedToBeReadCollection?.SelectedReligiousTextBookChapterVerses.OrderBy(x => x.Number).ToList() ?? [];
            CanPrint = (SelectedToBeReadCollection?.SelectedReligiousTextType?.Name ?? string.Empty) != "Zhuan Falun";
            StateHasChanged();
            if ((!IsDotNetHelperSet) && Verses.Any())
            {
                await SetDotNetHelper();
                IsDotNetHelperSet = true;
            }
        }

        public async void ResetVerseList()
        {
            DetailItems = [];
            TempDetailItems = [];
            Verses = [];
            await CancelFileProcessing();
        }

        private async Task ReadAllVerses()
        {
            IsReadingAll = true;
            if (CurrentlyReadDetailItem != null && (await CurrentlyReadDetailItem.GetIsSpeaking()))
            {
                await CurrentlyReadDetailItem.CancelSpeaking();
                return;
            }
            TempDetailItems = [.. DetailItems.OrderBy(x => x.Verse.Number)];
            await SpeakNextVerse();
        }

        private async Task SpeakNextVerse()
        {
            if (CurrentlyReadDetailItem != null && (await CurrentlyReadDetailItem.GetIsSpeaking()))
            {
                await CurrentlyReadDetailItem.CancelSpeaking();
                IsReadingAll = false;
            }
            CurrentlyReadDetailItem = TempDetailItems.FirstOrDefault();
            if (CurrentlyReadDetailItem != null)
            {
                TempDetailItems.Remove(CurrentlyReadDetailItem);

                await CurrentlyReadDetailItem.SpeakVerse();
            }
        }



        public string GetVerseAnchorString(ReligiousTextBookChapterVerse item) => $"verse-card-{item.Id}";




        public async Task CancelFileProcessing()
        {
            if (CurrentlyReadDetailItem != null)
            {
                await CurrentlyReadDetailItem.CancelSpeaking();
            }
        }
        private void OnSpeakingCancelled(VerseDetailComponent verseComponent)
        {
            if (CurrentlyReadDetailItem != null && verseComponent.FocusId == CurrentlyReadDetailItem.FocusId)
            {
                CurrentlyReadDetailItem = null;
            }

            TempDetailItems.Remove(verseComponent);

            if (IsReadingAll)
            {
                TempDetailItems = [];
                IsReadingAll = false;
            }
        }

        private async Task OnSelected(VerseDetailComponent verseComponent)
        {
            TempDetailItems = [.. DetailItems.Where(x => x.FocusId == verseComponent.FocusId)];
            await SpeakNextVerse();
        }


        private async Task OnVerseRead(VerseDetailComponent verseItem)
        {
            if (!verseItem.IsSuccessfulRead)
            {
                IsReadingAll = false;
                if (SelectedSpeechVoiceItem?.localService != null && !SelectedSpeechVoiceItem.localService.Value)
                {
                    ErrorMessage = SelectedSpeechVoiceItem == null
                        ? DefaultErrorMessage
                        : $"Speech failed. Selected voice [{SelectedSpeechVoiceItem.name}] is only available online. Are you online?";
                    if (JS != null)
                    {
                        try
                        {
                            await JS.InvokeVoidAsync("performToast");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: [{ex.Message}]");
                        }
                    }
                }
            }
            else
                if (TempDetailItems.Count > 0)
                {
                    await SpeakNextVerse();
                }
                else
                {
                    IsReadingAll = false;
                }

        }

        [JSInvokable]
        public async void SetSizeRange(int value)
        {
            RangeValue = value;
            StateHasChanged();
        }


        private async Task SetDefaultLanguageVoice(SpeechVoiceItem item)
        {
            // setDefaultLanguageVoice(lang, voiceItem)
            if (JS != null && SelectedReligiousTextLanguage != null)
            {
                try
                {
                    await JS.InvokeVoidAsync("setDefaultLanguageVoiceNet", SelectedReligiousTextLanguage.Code, item);
                    SelectedSpeechVoiceItem = await JS.InvokeAsync<SpeechVoiceItem>("getSelectedLanguageVoice", SelectedReligiousTextLanguage.Code);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: [{ex.Message}]");
                }
            }
        }

        public void Dispose() => dotNetHelperVersesViewer?.Dispose();
    }
}
