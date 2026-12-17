using System;
using System.Linq;
using StupidTemplate.Classes;
using UnityEngine;

namespace StupidTemplate.Menu
{
    /// <summary>
    /// Local presentation preferences for Eclipse Hyperion.
    /// These settings affect only the menu UI.
    /// </summary>
    public static class AppearanceSettings
    {
        private static int themeIndex;
        private static int languageIndex;
        private static int animationIndex;
        private static int fontIndex;
        private static Font[] availableFonts;
        private static bool loaded;

        private const string ThemeKey = "EclipseHyperion.Theme";
        private const string LanguageKey = "EclipseHyperion.Language";
        private const string AnimationKey = "EclipseHyperion.Animation";
        private const string FontKey = "EclipseHyperion.Font";

        public static void Load()
        {
            if (loaded)
                return;

            // Cache the game's available fonts before restoring the saved font index.
            Font[] fonts = GetFonts();
            themeIndex = Mathf.Clamp(PlayerPrefs.GetInt(ThemeKey, 0), 0, 2);
            languageIndex = Mathf.Clamp(PlayerPrefs.GetInt(LanguageKey, 0), 0, 1);
            animationIndex = Mathf.Clamp(PlayerPrefs.GetInt(AnimationKey, 0), 0, 2);
            fontIndex = fonts.Length == 0 ? 0 : Mathf.Clamp(PlayerPrefs.GetInt(FontKey, 0), 0, fonts.Length - 1);

            if (fonts.Length > 0)
                Settings.currentFont = fonts[fontIndex];

            ApplyTheme();
            loaded = true;
            RefreshAppearanceButtons();
        }

        private static void Save()
        {
            PlayerPrefs.SetInt(ThemeKey, themeIndex);
            PlayerPrefs.SetInt(LanguageKey, languageIndex);
            PlayerPrefs.SetInt(AnimationKey, animationIndex);
            PlayerPrefs.SetInt(FontKey, fontIndex);
            PlayerPrefs.Save();
        }

        public static string ThemeName => new[] { "Eclipse Purple", "Midnight Blue", "Crimson Night" }[themeIndex];
        public static string LanguageName => languageIndex == 0 ? "English" : "Español";
        public static string AnimationName => new[] { "Soft Pop", "Quick Pop", "Off" }[animationIndex];
        public static float AnimationDuration => new[] { 0.22f, 0.12f, 0f }[animationIndex];
        public static string FontName => GetFonts().Length == 0 ? "Default" : GetFonts()[fontIndex % GetFonts().Length].name;

        public static void CycleTheme()
        {
            themeIndex = (themeIndex + 1) % 3;
            ApplyTheme();
            Save();
            RefreshAppearanceButtons();
            Main.RecreateMenu();
        }

        private static void ApplyTheme()
        {
            Color backgroundA, backgroundB, buttonA, buttonB, enabledA, enabledB;

            switch (themeIndex)
            {
                case 1: // Midnight Blue
                    backgroundA = new Color(0.008f, 0.018f, 0.055f);
                    backgroundB = new Color(0.025f, 0.10f, 0.25f);
                    buttonA = new Color(0.025f, 0.055f, 0.12f);
                    buttonB = new Color(0.04f, 0.12f, 0.24f);
                    enabledA = new Color(0.10f, 0.32f, 0.78f);
                    enabledB = new Color(0.20f, 0.58f, 1.0f);
                    break;
                case 2: // Crimson Night
                    backgroundA = new Color(0.045f, 0.008f, 0.018f);
                    backgroundB = new Color(0.22f, 0.025f, 0.075f);
                    buttonA = new Color(0.12f, 0.025f, 0.045f);
                    buttonB = new Color(0.22f, 0.035f, 0.075f);
                    enabledA = new Color(0.72f, 0.08f, 0.22f);
                    enabledB = new Color(1.0f, 0.22f, 0.38f);
                    break;
                default: // Eclipse Purple
                    backgroundA = new Color(0.025f, 0.015f, 0.045f);
                    backgroundB = new Color(0.12f, 0.045f, 0.20f);
                    buttonA = new Color(0.075f, 0.045f, 0.11f);
                    buttonB = new Color(0.13f, 0.075f, 0.19f);
                    enabledA = new Color(0.36f, 0.12f, 0.68f);
                    enabledB = new Color(0.58f, 0.28f, 0.92f);
                    break;
            }

            Settings.backgroundColor = new ExtGradient { colors = ExtGradient.GetSimpleGradient(backgroundA, backgroundB) };
            Settings.buttonColors[0] = new ExtGradient { colors = ExtGradient.GetSimpleGradient(buttonA, buttonB) };
            Settings.buttonColors[1] = new ExtGradient { colors = ExtGradient.GetSimpleGradient(enabledA, enabledB) };
        }

        public static void CycleLanguage()
        {
            languageIndex = (languageIndex + 1) % 2;
            Save();
            RefreshAppearanceButtons();
            Main.RecreateMenu();
        }

        public static void CycleAnimation()
        {
            animationIndex = (animationIndex + 1) % 3;
            Save();
            RefreshAppearanceButtons();
            Main.RecreateMenu();
        }

        public static void CycleFont()
        {
            Font[] fonts = GetFonts();
            if (fonts.Length == 0)
                return;

            fontIndex = (fontIndex + 1) % fonts.Length;
            Settings.currentFont = fonts[fontIndex];
            Save();
            RefreshAppearanceButtons();
            Main.RecreateMenu();
        }

        private static Font[] GetFonts()
        {
            if (availableFonts == null || availableFonts.Length == 0)
            {
                availableFonts = Resources.FindObjectsOfTypeAll<Font>()
                    .Where(font => font != null)
                    .GroupBy(font => font.name)
                    .Select(group => group.First())
                    .OrderBy(font => font.name)
                    .ToArray();

                if (availableFonts.Length > 0)
                {
                    Font current = Settings.currentFont;
                    int currentIndex = Array.FindIndex(availableFonts, font => font == current);
                    fontIndex = currentIndex >= 0 ? currentIndex : 0;
                }
            }

            return availableFonts ?? new Font[0];
        }

        private static void RefreshAppearanceButtons()
        {
            ButtonInfo[] appearance = Buttons.buttons[3];
            appearance[1].buttonText = "Color Theme: " + ThemeName;
            appearance[2].buttonText = "Font: " + FontName;
            appearance[3].buttonText = "Animation: " + AnimationName;
            appearance[4].buttonText = "Language: " + LanguageName;

            foreach (ButtonInfo[] category in Buttons.buttons)
            {
                foreach (ButtonInfo button in category)
                    button.overlapText = Translate(button.buttonText);
            }
        }

        private static string Translate(string key)
        {
            if (languageIndex == 0)
                return key;

            if (key.StartsWith("Color Theme: ")) return "Tema de color: " + ThemeName;
            if (key.StartsWith("Font: ")) return "Fuente: " + FontName;
            if (key.StartsWith("Animation: ")) return "Animación: " + AnimationName;
            if (key.StartsWith("Language: ")) return "Idioma: " + LanguageName;

            switch (key)
            {
                case "Settings": return "Ajustes";
                case "Appearance": return "Apariencia";
                case "About": return "Acerca de";
                case "Return to Home": return "Volver al inicio";
                case "Right Hand": return "Mano derecha";
                case "Notifications": return "Notificaciones";
                case "FPS Counter": return "Contador de FPS";
                case "Disconnect Button": return "Botón desconectar";
                case "Eclipse Hyperion": return "Eclipse Hyperion";
                case "Version 1.0.0": return "Versión 1.0.0";
                default: return key;
            }
        }
    }
}
