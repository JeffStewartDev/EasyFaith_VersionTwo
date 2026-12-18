// window.IEnumerable_ReligiousTextBookChapterVerse = {
//     get
//         : () => window.localStorage['IEnumerable_ReligiousTextBookChapterVerse'],
//     set
//         : (value) => window.localStorage['IEnumerable_ReligiousTextBookChapterVerse'] = value
// };

const getStoredTheme = () => localStorage.getItem('theme');
const setStoredTheme = theme => localStorage.setItem('theme', theme);

const getPreferredTheme = () => {
    const storedTheme = getStoredTheme()
    if (storedTheme) {
        return storedTheme
    }

    return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light'
};



const setTheme = theme => {
    if (theme === 'auto') {
        document.documentElement.setAttribute('data-bs-theme', (window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light'))
    } else {
        document.documentElement.setAttribute('data-bs-theme', theme)
    }
};


const showActiveTheme = (theme, focus = false) => {

    let activeId = `selection-btn-theme-${theme}`;
    let themeActiveButton = document.querySelector(`#${activeId}`);

    if (!themeActiveButton) {
        return;
    }

    document.querySelectorAll('[data-bs-theme-value]').forEach(element => {
        element.classList.remove('active')
        element.classList.remove('btn-primary')
        element.setAttribute('aria-pressed', 'false')
    })


    themeActiveButton.classList.add('active');
    themeActiveButton.classList.add('btn-primary');
    themeActiveButton.setAttribute('aria-pressed', 'true');
    if (focus) {
        themeActiveButton.focus();
    }


};











