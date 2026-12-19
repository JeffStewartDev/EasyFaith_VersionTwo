
var dotNetHelperVerseViewerComponent;
const verseViewerComponentSynth = window.speechSynthesis;

var rangeInput;
var rangeOutput;

function setDotNetHelperVerseViewerComponent(value, defaultvalue) {
    dotNetHelperVerseViewerComponent = value;
    rangeInput = document.querySelector('#textRange4');
    rangeOutput = document.querySelector('#textRangeValue');
    // Set initial value
    if (rangeInput && rangeOutput) {
        rangeInput.value = defaultvalue;
        rangeOutput.textContent = rangeInput.value;

        rangeInput.addEventListener('input', function () {
            rangeOutput.textContent = this.value;
            try {
                window.setSizeRange(this.valueAsNumber);
            } catch (e) {

            }
        });
    }
}

window.setSizeRange = (val) => {
    return dotNetHelperVerseViewerComponent.invokeMethodAsync('SetSizeRange', val);
};

function getIsLanguageSupported(lang) {
    let voices = window.speechSynthesis.getVoices();
    if (!voices) {
        return false;
    }

    let voiceValue = voices.find(function (e) {
        //return e.lang.toLowerCase().startsWith(lang.toLowerCase())
        return e.lang.toLowerCase().startsWith(lang.toLowerCase())
    });
    var result = new SpeechVoiceItem(voiceValue);
    return result;
}
class SpeechVoiceItem {
    constructor(voiceValue) {
        if (voiceValue) {
            this.Default = voiceValue.default;
            this.Lang = voiceValue.lang;
            this.IsLocalService = voiceValue.localService;
            this.Name = voiceValue.name;
            this.VoiceUri = voiceValue.voiceURI;
            this.VoiceItem = voiceValue;
        }
    }
}

function performToast() {
    let toastElList = document.querySelectorAll('#speechErrorToast');
    if (toastElList && toastElList.length > 0) {
        let toastBootstrap = bootstrap.Toast.getOrCreateInstance(toastElList[0]);
        toastBootstrap.show();
    }
}

