




class voice_item {
    constructor(lang, voiceURI) {
        this.lang = lang;
        this.voiceURI = voiceURI;
    }
}

class speech_voice_item {
    constructor(voiceLang, voice) {
        this.voiceLang = voiceLang;
        this.voice = voice;
    }
}

class verse_to_speak {
    constructor(verseId, verseText) {
        this.verseId = verseId;
        this.verseText = verseText;
    }
}


var selected_language_speech_voice_collection = [];
var speech_voice_collection = [];
var verseCollection = [];
var selectedLang = "en";
var utterPitch = 1;
var utterRate = 1;
var dotNetHelperVerseDetailComponent;
const synth = window.speechSynthesis;

window.setOnVerseRead = (result) => {
    return dotNetHelperVerseDetailComponent.invokeMethodAsync('SetOnVerseRead', result);
};

window.onError = (value) => {
    return dotNetHelperVerseDetailComponent.invokeMethodAsync('SpeechOnError', value);
};



function setDotNetHelperVerseDetailComponent(value) {
    dotNetHelperVerseDetailComponent = value;
}


function setAllVoices() {
    speech_voice_collection = [];

    let voices = synth.getVoices();
    if (!voices) { return; }

    for (var i = 0; i < voices.length; i++) {
        speech_voice_collection.push(new speech_voice_item(voices[i].lang, voices[i]));
    }
}

function setLanguageDefaultVoices() {
    selected_language_speech_voice_collection = [];
    if (!speech_voice_collection) {
        setAllVoices();
    }

    for (var i = 0; i < speech_voice_collection.length; i++) {
        if (speech_voice_collection[i].voice.default) {
            // selectedLang = speech_voice_collection[i].voiceLang;
            selected_language_speech_voice_collection.push(new voice_item(speech_voice_collection[i].voiceLang, speech_voice_collection[i].voice.voiceURI));
        }
    }
}


function setDefaultLanguageVoice(lang, voiceItem) {
    if (!selected_language_speech_voice_collection) {
        selected_language_speech_voice_collection = [];
    }

    for (var i = 0; i < selected_language_speech_voice_collection.length; i++) {
        if (selected_language_speech_voice_collection.lang == lang) {
            delete selected_language_speech_voice_collection[i];
        }
    }

    if (voiceItem) {
        selected_language_speech_voice_collection.push(new voice_item(voiceItem.voice.lang, voiceItem.voice.voiceURI));
    }
}

function getLanguageDefaultVoice(lang = 'en') {
    selected_language_speech_voice_collection = [];
    if (!selected_language_speech_voice_collection) {
        selected_language_speech_voice_collection = [];
    }

    let defaultVoices = speech_voice_collection.find(function (speechVoiceItem) {
        return speechVoiceItem.voice.default;
    });

    if (!defaultVoices) { return; }

    for (var i = 0; i < defaultVoices.length; i++) {
        selected_language_speech_voice_collection.push(new voice_item(voices[i].lang, voices[i].voiceURI));
    }
}

function getFirstVoice(lang = 'en') {
    if (!speech_voice_collection) {
        setAllVoices();
    }
    if (!speech_voice_collection) {
        return undefined;
    }
    let langVoiceResult = speech_voice_collection.find(function (speechVoiceItem) {
        return speechVoiceItem.voiceLang.toLowerCase().startsWith(lang.toLowerCase()) && speechVoiceItem.voice.default;
    });
    if (!langVoiceResult) {
        langVoiceResult = speech_voice_collection.find(function (speechVoiceItem) {
            return speechVoiceItem.voiceLang.toLowerCase().startsWith(lang.toLowerCase());
        });
    } else {
        langVoiceResult = speech_voice_collection[0];
    }
    if (langVoiceResult) {
        setDefaultLanguageVoice(lang, langVoiceResult);
    }
    return langVoiceResult;
}

function getVoice(voiceItem) {
    if (!voiceItem) { return undefined; }
    if (!speech_voice_collection) {
        setAllVoices();
    }

    let langVoices = speech_voice_collection.find(function (speechVoiceItem) {
        return speechVoiceItem.voiceLang.toLowerCase().startsWith(voiceItem.lang.toLowerCase()) && speechVoiceItem.voice.voiceURI == voiceItem.voiceURI;
    });
    if (!langVoices) {
        return undefined;
    }
    return langVoices;
}


function getSpeakingVoice(lang = 'en') {
    if (!selected_language_speech_voice_collection) {
        selected_language_speech_voice_collection = [];
    }
    if (!speech_voice_collection) {
        setAllVoices();
    }

    let selectedVoice = selected_language_speech_voice_collection.find(function (voiceItem) {
        return voiceItem.lang.toLowerCase().startsWith(lang.toLowerCase());
    });

    if (selectedVoice) {
        return getVoice(selectedVoice);
    }
    return getFirstVoice(lang);
}




function addToVerseCollection(verseId, verseText) {
    if (!verseCollection) {
        verseCollection = [];
    }

    let verseValue = verseCollection.find(function (e) {
        return e.verseId === verseId
    });

    if (!verseValue) {
        verseCollection.push(new verse_to_speak(verseId, verseText));
    }

}

function setVoiceLanguage(lang = "en") {
    selectedLang = lang;
}

function cancelSpeaking() {
    if (synth.speaking) {
        synth.cancel();
    }
}


function getIsSpeaking() {
    return synth.speaking;
}


function speakVerse(selectedVerseId) {
    try {
        if (!verseCollection) {
            verseCollection = [];
        }
        let verseValue = verseCollection.find(function (e) {
            return e.verseId === selectedVerseId
        });
        if (verseValue) {
            readVerse(verseValue);
        }

    } catch (e) {
        window.setOnVerseRead(false);
    }
}



function readVerse(verseValue) {
    let verseLocation = document.querySelector(`#${verseValue.verseId}`);
    if (verseLocation) {
        verseLocation.scrollIntoView();
    }

    if (!speech_voice_collection || speech_voice_collection.length == 0) {
        setAllVoices();
        setLanguageDefaultVoices();
    }

    if (synth.speaking) {
        synth.cancel();
        window.setOnVerseRead(true);
        return;
    }

    if (verseValue.verseText !== "") {
        let utterThis = new SpeechSynthesisUtterance(verseValue.verseText);

        utterThis.onend = function (event) {
            window.setOnVerseRead(true);
        };

        utterThis.onerror = function (event) {
            window.setOnVerseRead(true);
            if (event.error == "synthesis-failed" && !event.currentTarget.voice.localService) {
                console.error("Speech failed. Selected voice is only available online. Are you online?");
            }
            else
                if (event.error != "interrupted") {
                    console.error(`SpeechSynthesisUtterance.onerror: [${event.error}]`);
                }
            window.setOnVerseRead(true);
            return;
        };

        let voiceItemTmp = getSpeakingVoice(selectedLang);
        utterThis.voice = voiceItemTmp.voice;
        utterThis.pitch = utterPitch; // pitch.value;
        utterThis.rate = utterRate; // rate.value;
        if (utterThis.voice) {
            try {
                synth.speak(utterThis);
            } catch (e) {

            }
        } else {
            window.setOnVerseRead(true);
            console.error("Unable to find computer voice to speak.");
        }
    }

}


