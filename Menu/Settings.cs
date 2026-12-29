using StupidTemplate.Classes;
using UnityEngine;

namespace StupidTemplate
{
    public class Settings
    {
        // Eclipse Hyperion visual identity: deep black-purple surfaces and violet accents.
        public static ExtGradient backgroundColor = new ExtGradient
        {
            colors = ExtGradient.GetSimpleGradient(
                new Color(0.025f, 0.015f, 0.045f),
                new Color(0.12f, 0.045f, 0.20f))
        };

        public static ExtGradient[] buttonColors = new ExtGradient[]
        {
            new ExtGradient
            {
                colors = ExtGradient.GetSimpleGradient(
                    new Color(0.075f, 0.045f, 0.11f),
                    new Color(0.13f, 0.075f, 0.19f))
            }, // Disabled
            new ExtGradient
            {
                colors = ExtGradient.GetSimpleGradient(
                    new Color(0.36f, 0.12f, 0.68f),
                    new Color(0.58f, 0.28f, 0.92f))
            } // Enabled
        };

        public static Color[] textColors = new Color[]
        {
            new Color(0.91f, 0.87f, 0.98f), // Disabled
            Color.white // Enabled
        };

        public static Font currentFont = Resources.GetBuiltinResource(typeof(Font), "Arial.ttf") as Font;

        public static bool fpsCounter = true;
        public static bool disconnectButton = true;
        public static bool rightHanded;
        public static bool disableNotifications;

        public static KeyCode keyboardButton = KeyCode.Q;

        public static Vector3 menuSize = new Vector3(0.1f, 1f, 1f);
        public static int buttonsPerPage = 8;

        public static float gradientSpeed = 0.35f;

        private const string RightHandKey = "EclipseHyperion.RightHanded";
        private const string NotificationsKey = "EclipseHyperion.DisableNotifications";
        private const string FpsCounterKey = "EclipseHyperion.FpsCounter";
        private const string DisconnectButtonKey = "EclipseHyperion.DisconnectButton";
        private static bool preferencesLoaded;

        public static void LoadPreferences()
        {
            if (preferencesLoaded)
                return;
            rightHanded = PlayerPrefs.GetInt(RightHandKey, 0) == 1;
            disableNotifications = PlayerPrefs.GetInt(NotificationsKey, 0) == 1;
            fpsCounter = PlayerPrefs.GetInt(FpsCounterKey, 1) == 1;
            disconnectButton = PlayerPrefs.GetInt(DisconnectButtonKey, 1) == 1;
            preferencesLoaded = true;
        }

        public static void SavePreferences()
        {
            PlayerPrefs.SetInt(RightHandKey, rightHanded ? 1 : 0);
            PlayerPrefs.SetInt(NotificationsKey, disableNotifications ? 1 : 0);
            PlayerPrefs.SetInt(FpsCounterKey, fpsCounter ? 1 : 0);
            PlayerPrefs.SetInt(DisconnectButtonKey, disconnectButton ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
