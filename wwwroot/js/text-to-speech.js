var voiceCollection = [];
const synth = window.speechSynthesis;

let addToVoiceCollection = (verseId, verseLang, verseText) => {
    if (!voiceCollection) {
        voiceCollection = [];
    }
    voiceCollection.push(new text_to_speech(verseId, verseLang, verseText));
    return true;
}

let speakVerse = (selectedVerseId) => {
    if (!voiceCollection) {
        voiceCollection = [];
    }
    let verseValue = voiceCollection.find(function (e) {
        return e.verseId = selectedVerseId
    });
    if (verseValue && verseValue[0]) {
        verseValue[0].readVerse();
    }

}

class text_to_speech {
    constructor(verseId, verseLang, verseText) {
        this.verseId = verseId;
        this.verseLang = verseLang;
        this.verseText = verseText;
    }

    readVerse() {
        let verseLocation = document.querySelector(`#${verseId}`);
        if (verseLocation) {
            verseLocation.focus();
        }


        if (synth.speaking) {
            //console.error("speechSynthesis.speaking");
            //return;

            synth.cancel();

        }

        if (verseText !== "") {
            let utterThis = new SpeechSynthesisUtterance(verseText);

            utterThis.onend = function (event) {
                // consider a notification of some sort
                console.log("SpeechSynthesisUtterance.onend");
            };

            utterThis.onerror = function (event) {
                // consider a notification/toast of some sort
                console.error("SpeechSynthesisUtterance.onerror");
            };

            utterThis.voice = getSpeakingVoice();
            utterThis.pitch = 1; // pitch.value;
            utterThis.rate = 1; // rate.value;
            if (utterThis.voice) {
                synth.speak(utterThis);
            } else {
                console.error("Unable to find computer voice to speak.");
            }
        }

    }

    getSpeakingVoice(lang = 'en') {
        let voices = synth.getVoices();
        if (!voices) {
            return null;
        }
        let voiceValue = voices.find(function (e) {
            return e.toLowerCase().startsWith(lang.toLowerCase())
        });

        let defaultEnVoiceValue = voices.find(function (e) {
            return e.toLowerCase().startsWith('en')
        });

        return voiceValue[0] ?? defaultEnVoiceValue ?? voices[0];
    }



}





