using StupidTemplate.Classes;
using static StupidTemplate.Menu.Main;
using static StupidTemplate.Settings;

namespace StupidTemplate.Menu
{
    // Eclipse Hyperion exposes local menu and presentation settings only.
    public class Buttons
    {
        public static ButtonInfo[][] buttons = new ButtonInfo[][]
        {
            new ButtonInfo[] // Home
            {
                new ButtonInfo { buttonText = "Settings", method = () => currentCategory = 1, isTogglable = false, toolTip = "Open menu settings." },
                new ButtonInfo { buttonText = "Appearance", method = () => currentCategory = 3, isTogglable = false, toolTip = "Customize the menu appearance." },
                new ButtonInfo { buttonText = "About", method = () => currentCategory = 2, isTogglable = false, toolTip = "View project information." }
            },

            new ButtonInfo[] // Settings
            {
                new ButtonInfo { buttonText = "Return to Home", method = () => currentCategory = 0, isTogglable = false, toolTip = "Return to the home page." },
                new ButtonInfo { buttonText = "Right Hand", enableMethod = () => { rightHanded = true; Settings.SavePreferences(); }, disableMethod = () => { rightHanded = false; Settings.SavePreferences(); }, enabled = rightHanded, toolTip = "Choose the hand used to position the menu." },
                new ButtonInfo { buttonText = "Notifications", enableMethod = () => { disableNotifications = false; Settings.SavePreferences(); }, disableMethod = () => { disableNotifications = true; Settings.SavePreferences(); }, enabled = !disableNotifications, toolTip = "Toggle local menu notifications." },
                new ButtonInfo { buttonText = "FPS Counter", enableMethod = () => { fpsCounter = true; Settings.SavePreferences(); }, disableMethod = () => { fpsCounter = false; Settings.SavePreferences(); }, enabled = fpsCounter, toolTip = "Toggle the local FPS display." },
                new ButtonInfo { buttonText = "Disconnect Button", enableMethod = () => { disconnectButton = true; Settings.SavePreferences(); }, disableMethod = () => { disconnectButton = false; Settings.SavePreferences(); }, enabled = disconnectButton, toolTip = "Show or hide the standard disconnect button." }
            },

            new ButtonInfo[] // About
            {
                new ButtonInfo { buttonText = "Return to Home", method = () => currentCategory = 0, isTogglable = false, toolTip = "Return to the home page." },
                new ButtonInfo { buttonText = "Eclipse Hyperion", isTogglable = false, toolTip = "Purple and black Gorilla Tag menu project." },
                new ButtonInfo { buttonText = "Version 1.1.0", isTogglable = false, toolTip = "Current project version." }
            },

            new ButtonInfo[] // Appearance
            {
                new ButtonInfo { buttonText = "Return to Home", method = () => currentCategory = 0, isTogglable = false, toolTip = "Return to the home page." },
                new ButtonInfo { buttonText = "Color Theme: " + AppearanceSettings.ThemeName, method = AppearanceSettings.CycleTheme, isTogglable = false, toolTip = "Cycle through the available menu color themes." },
                new ButtonInfo { buttonText = "Font: " + AppearanceSettings.FontName, method = AppearanceSettings.CycleFont, isTogglable = false, toolTip = "Choose an available font loaded by the game." },
                new ButtonInfo { buttonText = "Animation: " + AppearanceSettings.AnimationName, method = AppearanceSettings.CycleAnimation, isTogglable = false, toolTip = "Choose the menu opening animation." },
                new ButtonInfo { buttonText = "Language: " + AppearanceSettings.LanguageName, method = AppearanceSettings.CycleLanguage, isTogglable = false, toolTip = "Switch the menu between English and Spanish." }
            }
        };
    }
}
