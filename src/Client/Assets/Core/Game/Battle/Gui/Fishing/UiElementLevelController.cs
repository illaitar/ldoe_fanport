// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Fishing.UiElementLevelController
namespace Assets.Core.Game.Battle.Gui.Fishing
{
    public class UiElementLevelController : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.RectTransform Transform;
        public float MaxLevel;
        public float MinLevel;

        // PORTED_RVA: 0x4ca4e00
        public void SetLevel(float level)
        {
            Transform.anchoredPosition = global::UnityEngine.Vector2.Lerp(
                new global::UnityEngine.Vector2(Transform.anchoredPosition.x, MinLevel),
                new global::UnityEngine.Vector2(Transform.anchoredPosition.x, MaxLevel),
                level);
        }

        // PORTED_RVA: 0x4ca51a8
        public UiElementLevelController()
        {
        }
    }
}
