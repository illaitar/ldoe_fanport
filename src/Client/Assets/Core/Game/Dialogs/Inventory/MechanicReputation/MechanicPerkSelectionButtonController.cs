// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicPerkSelectionButtonController
namespace Assets.Core.Game.Dialogs.Inventory.MechanicReputation
{
    public class MechanicPerkSelectionButtonController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicPerkSelectionButtonContainer Container;
        private string _perkId;
        private string _transportId;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<string> _selection;

        // PORTED_RVA: 0x50b55c0
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<string> selection, string perkId, string transportId)
        {
            if (InitedController)
            {
                return;
            }
            _perkId = perkId;
            _transportId = transportId;
            _manager = manager;
            _selection = selection;
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.RootGo, true);
            Attach();
            CallInited();
        }

        // PORTED_RVA: 0x50b5780
        public void Enabled(bool isEnabled)
        {
            Container.CanvasGroup.interactable = isEnabled;
            for (int i = 0; i < Container.SelectionImages.Length; i++)
            {
                Container.SelectionImages[i].enabled = isEnabled;
            }
        }

        // PORTED_RVA: 0x50b580c
        public void Show(string perkId, float index)
        {
            _perkId = perkId;
            StopAllCoroutines();
            StartCoroutine(Animate((Container.Animation.clip.length * index) / 3f));
        }

        // PORTED_RVA: 0x50b5884
        private global::System.Collections.IEnumerator Animate(float delay)
        {
            Enabled(false);
            Container.CanvasGroup.alpha = 0f;
            yield return new global::UnityEngine.WaitForSeconds(delay);
            _manager.SoundManager.PlaySound("sounds_interface_perk_plate");
            Container.CanvasGroup.alpha = 1f;
            DrawPerk();
            while (Container.Animation.isPlaying)
            {
                yield return new global::UnityEngine.WaitForEndOfFrame();
            }
            Enabled(true);
        }

        // PORTED_RVA: 0x50b5928
        private void DrawPerk()
        {
            var perkView = _manager.References.TransportPerkViews[_transportId].Perks[_perkId];
            var transport = _manager.Player.Transport.Get<global::Assets.Core.Models.Transport.TransportModel>(_transportId);
            var perk = transport.Perks[perkView.Id];
            int currentGradeIndex = perk.CurrentGradeIndex;
            int gradesCount = perk.Description.Grades.Count;
            Container.Level.text = currentGradeIndex == gradesCount - 2
                ? global::I2.Loc.LocalizationManager.GetTranslation("ui_short_maximum")
                : string.Format(global::I2.Loc.LocalizationManager.GetTranslation("ui_reputation_item_window_level"), currentGradeIndex + 2);
            var ribbonColor = perkView.RibbonColor;
            global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.RibbonImage, perkView.RibbonColor);
            var bgColor = global::UnityEngine.Color.Lerp(ribbonColor, global::UnityEngine.Color.black, Container.RibbonColorToBlackCoefForBackground);
            global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.LeftRibbonImage, bgColor);
            global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.RightRibbonImage, bgColor);
            Container.Title.text = global::I2.Loc.LocalizationManager.GetTranslation(perkView.Caption);
            Container.Icon.sprite = _manager.LoadManager.GetSprite(perkView.Icon);
            Container.Icon.SetNativeSize();
        }

        // PORTED_RVA: 0x50b5dc0
        private void OnItemSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<string> self, string oldItem, string newItem)
        {
            UpdateSelection(newItem);
        }

        // PORTED_RVA: 0x50b5dc8
        private void UpdateSelection(string newItem)
        {
            Container.Selection.State = newItem == _perkId ? 1 : 0;
        }

        // PORTED_RVA: 0x50b5e0c
        private void OnButtonClick()
        {
            _selection.Item = _perkId;
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
        }

        // PORTED_RVA: 0x50b5670
        private void Attach()
        {
            _selection.Selected += OnItemSelected;
            Container.Button.onClick.AddListener(OnButtonClick);
        }

        // PORTED_RVA: 0x50b5e90
        private void Detach()
        {
            _selection.Selected -= OnItemSelected;
            Container.Button.onClick.RemoveListener(OnButtonClick);
        }

        // PORTED_RVA: 0x50b5fa0
        public override void Dispose()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.RootGo, false);
            if (!InitedController)
            {
                return;
            }
            Detach();
            StopAllCoroutines();
            CallDisposed();
        }

        // PORTED_RVA: 0x50b5ff8
        public MechanicPerkSelectionButtonController()
        {
        }
    }
}
