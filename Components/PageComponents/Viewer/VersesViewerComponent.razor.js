
var dotNetHelperVerseViewerComponent;

var rangeInput;
var rangeOutput;
var textRangeSpeed;
var textSpeedRangeValue;
var textRangePitch;
var textPitchRangeValue;

function setDotNetHelperVerseViewerComponent(value, defaultvalue) {
    dotNetHelperVerseViewerComponent = value;
    rangeInput = document.querySelector('#textRange4');
    rangeOutput = document.querySelector('#textRangeValue');
    // Set initial value
    if (rangeInput && rangeOutput) {
        rangeInput.value = defaultvalue;
        rangeOutput.textContent = `[${rangeInput.value}]`;

        rangeInput.addEventListener('input', function () {
            rangeOutput.textContent = `[${this.value}]`;
            try {
                window.setSizeRange(this.valueAsNumber);
            } catch (e) {

            }
        });
    }

    textRangeSpeed = document.querySelector('#textRangeSpeed');
    textSpeedRangeValue = document.querySelector('#textSpeedRangeValue');

    if (textRangeSpeed && textSpeedRangeValue) {
        textRangeSpeed.value = getSpeechSpeed();
        textSpeedRangeValue.textContent = `[${textRangeSpeed.value}]`; 

        textRangeSpeed.addEventListener('input', function () {
            textSpeedRangeValue.textContent = `[${this.value}]`;
            try {
                setSpeechSpeed(this.valueAsNumber);
            } catch (e) {

            }
        });
    }


    textRangePitch = document.querySelector('#textRangePitch');
    textPitchRangeValue = document.querySelector('#textPitchRangeValue');


    if (textRangePitch && textPitchRangeValue) {
        textRangePitch.value = getSpeechPitch();
        textPitchRangeValue.textContent = `[${textRangePitch.value}]`;

        textRangePitch.addEventListener('input', function () {
            textPitchRangeValue.textContent = `[${this.value}]`;
            try {
                setSpeechPitch(this.valueAsNumber);
            } catch (e) {

            }
        });
    }

}

window.setSizeRange = (val) => {
    return dotNetHelperVerseViewerComponent.invokeMethodAsync('SetSizeRange', val);
};



