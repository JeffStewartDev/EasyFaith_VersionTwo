// JavaScript for SelectionPicker component

var dotNetHelperSelector;

function setDotNetHelperSelector(value) {
    dotNetHelperSelector = value;
}

window.setOnModalChange = (isVisible) => {
    return dotNetHelperSelector.invokeMethodAsync('SetOnModalChange', isVisible);
};

function setPageTheme(toggle) {






    let theme = toggle.getAttribute('data-bs-theme-value');
    setStoredTheme(theme);
    setTheme(theme);
    showActiveTheme(theme, true);
}


function setUpButtons() {

    let storedTheme = localStorage.getItem('theme');
    let activeId = `selection-btn-theme-${storedTheme}`;
    let themeActiveButton = document.querySelector(`#${activeId}`);

    if (themeActiveButton) {
        document.querySelectorAll('[data-bs-theme-value]').forEach(element => {
            element.classList.remove('active')
            element.classList.remove('btn-primary')
            element.setAttribute('aria-pressed', 'false')
        })


        themeActiveButton.classList.add('active');
        themeActiveButton.classList.add('btn-primary');
        themeActiveButton.setAttribute('aria-pressed', 'true');
    }
}






setTheme(getPreferredTheme())


window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', () => {
    let storedTheme = getStoredTheme()
    if (storedTheme !== 'light' && storedTheme !== 'dark') {
        setTheme(getPreferredTheme())
    }
})

function setUpGameDiv() {
    let myModalEl = document.querySelector('#lljModal');
    if (myModalEl) {
        myModalEl.addEventListener('hidden.bs.modal', event => {
            let gameDiv = document.querySelector('#llj-game-div');
            if (gameDiv) {
                window.setOnModalChange(false);
            }
        });
        myModalEl.addEventListener('shown.bs.modal', event => {
            let gameDiv = document.querySelector('#llj-game-div');
            if (gameDiv) {
                window.setOnModalChange(true);
            }
        });
    }
}