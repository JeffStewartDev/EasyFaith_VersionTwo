


class voice_item {
    constructor(lang, voiceURI) {
        this.lang = lang;
        this.voiceURI = voiceURI;
    }
}

class speech_voice_item {
    constructor(lang, voice) {
        this.lang = lang;
        this.voice = voice;
    }
}

class verse_to_speak {
    constructor(verseId, verseText) {
        this.verseId = verseId;
        this.verseText = verseText;
    }
}

class SpeechVoiceItem {
    constructor(voiceValue) {
        if (voiceValue) {
            if (voiceValue.default == undefined) {
                this.Default = voiceValue.Default;
            } else {
                this.Default = voiceValue.default;
            }
            this.lang = voiceValue.lang;
            this.localService = voiceValue.localService;
            this.name = voiceValue.name;
            this.voiceURI = voiceValue.voiceURI;
            this.voiceValue = JSON.stringify(voiceValue);
        }
    }
}


const get_selected_language_speech_voice_collection = () => JSON.parse(localStorage.getItem('selected_language_speech_voice_collection'));
const set_selected_language_speech_voice_collection = value => localStorage.setItem('selected_language_speech_voice_collection', JSON.stringify(value));


var speechVoiceCollectionStorageItem;
const get_speech_voice_collection = () => speechVoiceCollectionStorageItem;
const set_speech_voice_collection = value => speechVoiceCollectionStorageItem = value;



const get_selectedLang = () => localStorage.getItem('selectedLang');
const set_selectedLang = value => localStorage.setItem('selectedLang', value);



window.setOnVerseRead = (result) => {
    return dotNetHelperVerseDetailComponent.invokeMethodAsync('SetOnVerseRead', result);
};

window.onError = (value) => {
    return dotNetHelperVerseDetailComponent.invokeMethodAsync('SpeechOnError', value);
};




function getAllVoices() {
    let collection = [];
    let voices = synth.getVoices();
    if (!voices) { return; }
    for (var i = 0; i < voices.length; i++) {
        collection.push(new SpeechVoiceItem(voices[i]));
    }
    // return JSON.stringify(collection);
    return collection;
};





function getSelectedLanguageVoice(lang = "en") {
    let voiceItm = getSpeakingVoice(lang);
    if (!voiceItm) {
        return;
    }
    let result = new SpeechVoiceItem(voiceItm.voice);
    return result;
};






// set_selected_language_speech_voice_collection([]);
// set_speech_voice_collection([]);
// set_selectedLang("en");
var verseCollection = [];
var utterPitch = 1.0;
var utterRate = 1.0;
var dotNetHelperVerseDetailComponent;
const synth = window.speechSynthesis;


function setSpeechSpeed(speed) {
    utterRate = speed;
};


function setSpeechPitch(pitch) {
    utterPitch = pitch;
};


function getSpeechPitch() {
    return utterPitch;
}

function getSpeechSpeed() {
    return utterRate;
}

function setDotNetHelperVerseDetailComponent(value) {
    dotNetHelperVerseDetailComponent = value;
}


function setAllVoices() {
    //set_speech_voice_collection([]);
    // let collection = get_speech_voice_collection();
    // if (!collection) {
    //     collection = [];
    // }
    let collection = [];
    let voices = synth.getVoices();
    if (!voices) { return; }

    for (var i = 0; i < voices.length; i++) {
        collection.push(new speech_voice_item(voices[i].lang, voices[i]));
    }
    set_speech_voice_collection(collection);
}

function setLanguageDefaultVoices() {
    //set_selected_language_speech_voice_collection([]);

    let collection = get_selected_language_speech_voice_collection();
    if (!collection) {
        collection = [];
    }
    let get_speech_voice_collection_item = get_speech_voice_collection();
    if (!get_speech_voice_collection_item || get_speech_voice_collection_item.length == 0) {
        setAllVoices();
    }
    get_speech_voice_collection_item = get_speech_voice_collection();
    // collection = get_selected_language_speech_voice_collection();
    // if (!collection) {
    //     collection = [];
    // }

    if (get_speech_voice_collection_item && get_speech_voice_collection_item.length > 0) {
        for (var i = 0; i < get_speech_voice_collection_item.length; i++) {
            if (get_speech_voice_collection_item[i].voice.default) {
                // selectedLang = speech_voice_collection[i].voiceLang;
                let defaultLangAlreadySet = collection.find(function (speechVoiceItem) {
                    return speechVoiceItem.lang.toLowerCase().startsWith(get_speech_voice_collection_item[i].lang.toLowerCase());
                });
                if (!defaultLangAlreadySet) {
                    collection.push(new voice_item(get_speech_voice_collection_item[i].lang, get_speech_voice_collection_item[i].voice.voiceURI));
                }
            }
        }
    }
    set_selected_language_speech_voice_collection(collection);
}


function setDefaultLanguageVoiceNet(lang, voiceItem) {
    // if (!get_selected_language_speech_voice_collection()) {
    //     set_selected_language_speech_voice_collection([]);
    // }

    let collection = get_selected_language_speech_voice_collection();
    if (!collection) {
        collection = [];
    }

    for (var i = 0; i < collection.length; i++) {
        if (collection[i] && collection[i].lang.toLowerCase().startsWith(lang.toLowerCase())) {
            delete collection[i];
        }
    }

    if (voiceItem) {
        collection.push(new voice_item(voiceItem.lang, voiceItem.voiceURI));
    }


    let result = [];

    for (var i = 0; i < collection.length; i++) {
        if (collection[i]) {
            result.push(collection[i]);
        }
    }

    set_selected_language_speech_voice_collection(result);
}


function setDefaultLanguageVoice(lang, voiceItem) {
    // if (!get_selected_language_speech_voice_collection()) {
    //     set_selected_language_speech_voice_collection([]);
    // }

    let collection = get_selected_language_speech_voice_collection();
    if (!collection) {
        collection = [];
    }

    for (var i = 0; i < collection.length; i++) {
        if (collection[i] && collection[i].lang.toLowerCase().startsWith(lang.toLowerCase())) {
            delete collection[i];
        }
    }

    if (voiceItem) {
        collection.push(new voice_item(voiceItem.voice.lang, voiceItem.voice.voiceURI));
    }

    let result = [];

    for (var i = 0; i < collection.length; i++) {
        if (collection[i]) {
            result.push(collection[i]);
        }
    }

    set_selected_language_speech_voice_collection(result);
}

function getLanguageDefaultVoice(lang = 'en') {
    // set_selected_language_speech_voice_collection([]);
    // if (!get_selected_language_speech_voice_collection()) {
    //     set_selected_language_speech_voice_collection([]);
    // }


    let collection = get_selected_language_speech_voice_collection();
    if (!collection) {
        collection = [];
    }

    let get_speech_voice_collection_item = get_speech_voice_collection();
    let defaultVoices = get_speech_voice_collection_item.find(function (speechVoiceItem) {
        return speechVoiceItem.voice.default;
    });

    if (!defaultVoices) { return; }

    for (var i = 0; i < defaultVoices.length; i++) {
        collection.push(new voice_item(defaultVoices[i].lang, defaultVoices[i].voiceURI));
    }
    set_selected_language_speech_voice_collection(collection);
}

function getFirstVoice(lang = 'en') {

    let get_speech_voice_collection_item = get_speech_voice_collection();
    if (!get_speech_voice_collection_item) {
        get_speech_voice_collection_item = [];
    }
    if (!get_speech_voice_collection_item || get_speech_voice_collection_item.length == 0) {
        setAllVoices();
    }
    if (!get_speech_voice_collection_item || get_speech_voice_collection_item.length == 0) {
        return undefined;
    }
    let langVoiceResult = get_speech_voice_collection_item.find(function (speechVoiceItem) {
        return speechVoiceItem.lang.toLowerCase().startsWith(lang.toLowerCase()) && speechVoiceItem.voice.default;
    });
    if (!langVoiceResult) {
        langVoiceResult = get_speech_voice_collection_item.find(function (speechVoiceItem) {
            return speechVoiceItem.lang.toLowerCase().startsWith(lang.toLowerCase());
        });
    } else {
        langVoiceResult = get_speech_voice_collection_item[0];
    }
    if (langVoiceResult) {
        setDefaultLanguageVoice(lang, langVoiceResult);
    }
    return langVoiceResult;
}

function getVoice(voiceItem) {
    if (!voiceItem) { return undefined; }
    let get_speech_voice_collection_item = get_speech_voice_collection();
    if (!get_speech_voice_collection_item) {
        get_speech_voice_collection_item = [];
    }


    if (!get_speech_voice_collection_item || get_speech_voice_collection_item.length == 0) {
        setAllVoices();
    }

    let langVoices = get_speech_voice_collection_item.find(function (speechVoiceItem) {
        return speechVoiceItem.lang.toLowerCase().startsWith(voiceItem.lang.toLowerCase()) && speechVoiceItem.voice.voiceURI == voiceItem.voiceURI;
    });
    if (!langVoices) {
        return undefined;
    }
    return langVoices;
}


function getSpeakingVoice(lang = 'en') {

    let get_selected_language_speech_voice_collection_item = get_selected_language_speech_voice_collection();

    if (!get_selected_language_speech_voice_collection_item || get_selected_language_speech_voice_collection_item.length == 0) {
        get_selected_language_speech_voice_collection_item = [];
    }

    let get_speech_voice_collection_item = get_speech_voice_collection();
    if (!get_speech_voice_collection_item || get_speech_voice_collection_item.length == 0) {
        setAllVoices();
    }

    let selectedVoice = get_selected_language_speech_voice_collection_item.find(function (voiceItem) {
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
        verseCollection.push(new verse_to_speak(verseId, verseText.replace("\`","\'")));
    }

}

function setVoiceLanguage(lang = "en") {
    set_selectedLang(lang);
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

    let get_speech_voice_collection_item = get_speech_voice_collection();

    if (!get_speech_voice_collection_item || get_speech_voice_collection_item.length == 0) {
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

        let voiceItemTmp = getSpeakingVoice(get_selectedLang());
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



function getIsLanguageSupported(lang) {
    let voices = getAllVoices();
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

function performToast() {
    let toastElList = document.querySelectorAll('#speechErrorToast');
    if (toastElList && toastElList.length > 0) {
        let toastBootstrap = bootstrap.Toast.getOrCreateInstance(toastElList[0]);
        toastBootstrap.show();
    }
}
