// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
(() => {
    const messagePopup = document.getElementById("messagePopup");
    if (messagePopup) {
        bootstrap.Modal.getOrCreateInstance(messagePopup).show();
    }

    const root = document.documentElement;
    const themeChoice = document.getElementById("theme-choice");
    const fontSizeChoice = document.getElementById("font-size-choice");
    const fontSizeValue = document.getElementById("font-size-value");
    const accentColorChoice = document.getElementById("accent-color-choice");

    if (!themeChoice || !fontSizeChoice || !fontSizeValue || !accentColorChoice) {
        return;
    }

    const themes = ["light", "dark", "contrast"];
    const readPreference = (key, fallback) => {
        try {
            return localStorage.getItem(`societyManager.${key}`) ?? fallback;
        } catch (error) {
            console.warn("Appearance preferences could not be read.", error);
            return fallback;
        }
    };
    const savePreference = (key, value) => {
        try {
            localStorage.setItem(`societyManager.${key}`, value);
        } catch (error) {
            console.warn("Appearance preference could not be saved.", error);
        }
    };

    const savedTheme = readPreference("theme", "light");
    themeChoice.value = themes.includes(savedTheme) ? savedTheme : "light";
    root.dataset.theme = themeChoice.value;

    const savedFontSize = Number(readPreference("fontSize", "16"));
    fontSizeChoice.value = Number.isFinite(savedFontSize) && savedFontSize >= 14 && savedFontSize <= 22
        ? String(savedFontSize)
        : "16";
    const applyFontSize = () => {
        const fontSize = Number(fontSizeChoice.value);
        root.style.setProperty("--user-font-size", `${fontSize}px`);
        fontSizeValue.value = `${fontSize} px`;
        savePreference("fontSize", String(fontSize));
    };
    applyFontSize();

    const savedAccentColor = readPreference("accentColor", "#7189ce");
    accentColorChoice.value = /^#[0-9a-f]{6}$/i.test(savedAccentColor) ? savedAccentColor : "#7189ce";
    const applyAccentColor = () => {
        const color = accentColorChoice.value;
        root.style.setProperty("--user-accent", color);
        savePreference("accentColor", color);
    };
    applyAccentColor();

    themeChoice.addEventListener("change", () => {
        root.dataset.theme = themeChoice.value;
        savePreference("theme", themeChoice.value);
    });
    fontSizeChoice.addEventListener("input", applyFontSize);
    accentColorChoice.addEventListener("input", applyAccentColor);
})();
