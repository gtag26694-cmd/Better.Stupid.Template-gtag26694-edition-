using StupidTemplate.Classes;
using static StupidTemplate.Menu.Main;
using static StupidTemplate.Settings;

namespace StupidTemplate.Menu
{
    // Eclipse Hyperion currently exposes only local menu and presentation settings.
    // Gameplay-changing template examples are intentionally not included in the active menu.
    public class Buttons
    {
        public static ButtonInfo[][] buttons = new ButtonInfo[][]
        {
            new ButtonInfo[] // Home
            {
                new ButtonInfo { buttonText = "Settings", method = () => currentCategory = 1, isTogglable = false, toolTip = "Open Eclipse Hyperion settings." },
                new ButtonInfo { buttonText = "About", method = () => currentCategory = 2, isTogglable = false, toolTip = "View Eclipse Hyperion information." }
            },

            new ButtonInfo[] // Settings
            {
                new ButtonInfo { buttonText = "Return to Home", method = () => currentCategory = 0, isTogglable = false, toolTip = "Return to the home page." },
                new ButtonInfo { buttonText = "Right Hand", enableMethod = () => rightHanded = true, disableMethod = () => rightHanded = false, enabled = rightHanded, toolTip = "Choose the hand used to position the menu." },
                new ButtonInfo { buttonText = "Notifications", enableMethod = () => disableNotifications = false, disableMethod = () => disableNotifications = true, enabled = !disableNotifications, toolTip = "Toggle local menu notifications." },
                new ButtonInfo { buttonText = "FPS Counter", enableMethod = () => fpsCounter = true, disableMethod = () => fpsCounter = false, enabled = fpsCounter, toolTip = "Toggle the local FPS display." },
                new ButtonInfo { buttonText = "Disconnect Button", enableMethod = () => disconnectButton = true, disableMethod = () => disconnectButton = false, enabled = disconnectButton, toolTip = "Show or hide the standard disconnect button." }
            },

            new ButtonInfo[] // About
            {
                new ButtonInfo { buttonText = "Return to Home", method = () => currentCategory = 0, isTogglable = false, toolTip = "Return to the home page." },
                new ButtonInfo { buttonText = "Eclipse Hyperion", isTogglable = false, toolTip = "Purple and black Gorilla Tag menu project." },
                new ButtonInfo { buttonText = "Version 1.0.0", isTogglable = false, toolTip = "Current project version." }
            }
        };
    }
}
