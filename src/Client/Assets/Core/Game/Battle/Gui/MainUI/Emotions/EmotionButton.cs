// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Emotions.EmotionButton
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Emotions
{
    public class EmotionButton : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerEnterHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerExitHandler, global::UnityEngine.EventSystems.IPointerDownHandler
    {
        public global::UnityEngine.GameObject Root;
        public global::UnityEngine.UI.Image Icon;
        public global::UnityEngine.UI.Image Background;
        public global::UnityEngine.Color ActiveColor;
        public global::UnityEngine.Color PushedColor;
        public global::UnityEngine.Color InactiveColor;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<string> _selection;

        // PORTED_RVA: 0x4cdf538
        public string EmotionId { get; private set; }

        // PORTED_RVA: 0x4cdf540
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<string> selection, string emotionId)
        {
            EmotionId = emotionId;
            _selection = selection;
            var contentView = manager.References.ContentViews[EmotionId];
            Icon.sprite = manager.LoadManager.GetSprite(contentView.Sprite);
            Icon.SetNativeSize();
            Root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4cdf63c
        public void ResetColor()
        {
            Background.SetPreparedColor(InactiveColor);
        }

        // PORTED_RVA: 0x4cdf654
        public void OnPointerEnter(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            Background.SetPreparedColor(ActiveColor);
            _selection.Item = EmotionId;
        }

        // PORTED_RVA: 0x4cdf6bc
        public void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            Background.SetPreparedColor(InactiveColor);
            _selection.Item = null;
        }

        // PORTED_RVA: 0x4cdf724
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            Background.SetPreparedColor(PushedColor);
        }

        // PORTED_RVA: 0x4cdf73c
        public EmotionButton()
        {
        }
    }
}
