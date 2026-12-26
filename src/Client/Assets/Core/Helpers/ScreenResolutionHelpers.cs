// PORTED_CLASS: Assets.Core.Helpers.ScreenResolutionHelpers
namespace Assets.Core.Helpers
{
    public static class ScreenResolutionHelpers
    {
        // PORTED_RVA: 0x5b50998
        public static string ResolutionToString(global::UnityEngine.Vector2Int resolution, char separator = '\u0078')
        {
            return resolution.x.ToString() + separator.ToString() + resolution.y.ToString();
        }
    }
}
