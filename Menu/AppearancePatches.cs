using HarmonyLib;
using UnityEngine;

namespace StupidTemplate.Menu
{
    [HarmonyPatch(typeof(Main), nameof(Main.CreateMenu))]
    public static class AppearancePatches
    {
        [HarmonyPostfix]
        public static void AfterCreateMenu()
        {
            if (Main.menu == null)
                return;

            MenuOpenAnimation animation = Main.menu.AddComponent<MenuOpenAnimation>();
            animation.Configure(AppearanceSettings.AnimationDuration);
        }
    }

    public class MenuOpenAnimation : MonoBehaviour
    {
        private Vector3 targetScale;
        private float elapsed;
        private float duration = 0.2f;

        private void Awake()
        {
            targetScale = transform.localScale;
            transform.localScale = Vector3.zero;
        }

        public void Configure(float animationDuration)
        {
            duration = animationDuration;
        }

        private void Update()
        {
            if (duration <= 0f)
            {
                transform.localScale = targetScale;
                Destroy(this);
                return;
            }

            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - progress, 3f);
            transform.localScale = Vector3.LerpUnclamped(Vector3.zero, targetScale, eased);

            if (progress >= 1f)
                Destroy(this);
        }
    }
}
