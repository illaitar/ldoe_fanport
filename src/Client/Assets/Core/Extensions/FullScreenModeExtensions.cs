// PORTED_CLASS: Assets.Core.Extensions.FullScreenModeExtensions
namespace Assets.Core.Extensions
{
    public static class FullScreenModeExtensions
    {
        // PORTED_RVA: 0x5b5cd18
        public static global::UnityEngine.FullScreenMode StringToFullScreenMode(string str)
        {
            if (str == "exclusive_fullscreen")
            {
                return global::UnityEngine.FullScreenMode.ExclusiveFullScreen;
            }
            if (str == "fullscreen_window")
            {
                return global::UnityEngine.FullScreenMode.FullScreenWindow;
            }
            if (str == "windowed")
            {
                return global::UnityEngine.FullScreenMode.Windowed;
            }
            return global::UnityEngine.FullScreenMode.ExclusiveFullScreen;
        }
    }
}
