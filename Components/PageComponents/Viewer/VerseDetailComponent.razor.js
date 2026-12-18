var voiceCollection = [];
var dotNetHelperVerseDetailComponent;
const synth = window.speechSynthesis;

function setDotNetHelperVerseDetailComponent(value) {
    dotNetHelperVerseDetailComponent = value;
}

window.setOnVerseRead = (result) => {
    return dotNetHelperVerseDetailComponent.invokeMethodAsync('SetOnVerseRead', result);
};

window.onError = (value) => {
    return dotNetHelperVerseDetailComponent.invokeMethodAsync('SpeechOnError', value);
};


function addToVoiceCollection(verseId, verseLang, verseText) {
    if (!voiceCollection) {
        voiceCollection = [];
    }

    let verseValue = voiceCollection.find(function (e) {
        return e.verseId === verseId
    });


    if (!verseValue) {
        voiceCollection.push(new text_to_speech(verseId, verseLang, verseText));
    }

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
        if (!voiceCollection) {
            voiceCollection = [];
        }
        let verseValue = voiceCollection.find(function (e) {
            return e.verseId === selectedVerseId
        });
        if (verseValue) {
            verseValue.readVerse();
        }

    } catch (e) {
        window.setOnVerseRead(false);
    }
}



function getIsLanguageSupported(lang) {
    let voices = synth.getVoices();
    if (!voices) {
        return false;
    }

    let voiceValue = voices.find(function (e) {
        return e.lang.toLowerCase().startsWith(lang.toLowerCase())
    });

    return voiceValue != undefined;
}



class text_to_speech {
    constructor(verseId, verseLang, verseText) {
        this.verseId = verseId;
        this.verseLang = verseLang;
        this.verseText = verseText;
    }

    readVerse() {
        let verseLocation = document.querySelector(`#${this.verseId}`);
        if (verseLocation) {
            verseLocation.scrollIntoView();
        }


        if (synth.speaking) {
            //console.error("speechSynthesis.speaking");
            //return;

            synth.cancel();

        }

        if (this.verseText !== "") {
            let utterThis = new SpeechSynthesisUtterance(this.verseText);

            utterThis.onend = function (event) {
                // consider a notification of some sort
                // console.log("SpeechSynthesisUtterance.onend");
                window.setOnVerseRead(true);
            };

            utterThis.onerror = function (event) {
                // consider a notification/toast of some sort
                window.setOnVerseRead(false);
                if (event.error == "synthesis-failed" && !event.currentTarget.voice.localService) {
                    console.error("Speech failed. Selected voice is only available online. Are you online?");
                }
                else
                    if (event.error != "interrupted") {
                        console.error(`SpeechSynthesisUtterance.onerror: [${event.error}]`);
                    }
            };

            utterThis.voice = this.getSpeakingVoice(this.verseLang);
            utterThis.pitch = 1; // pitch.value;
            utterThis.rate = 1; // rate.value;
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

    getSpeakingVoice(lang = 'en') {
        let voices = synth.getVoices();
        if (!voices) {
            return undefined;
        }

        let voiceValue = voices.find(function (e) {
            return e.lang.toLowerCase().startsWith(lang.toLowerCase())
        });

        let defaultEnVoiceValue = voices.find(function (e) {
            return e.lang.toLowerCase().startsWith('en')
        });

        return voiceValue ?? defaultEnVoiceValue ?? voices[0];
    }



}


