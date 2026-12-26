// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.RoofButtonController
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public class RoofButtonController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        public RoofButtonContainer Container;
        private BuilderController _builderController;
        private Selection<BuilderUiTabControllerBase> _currentTab;
        private bool _isVisible;

        // PORTED_RVA: 0x4caa498
        public void Init(BuilderController builderController, Selection<BuilderUiTabControllerBase> tab)
        {
            _builderController = builderController;
            _currentTab = tab;
            _currentTab.Selected += OnTabChanged;
        }

        // PORTED_RVA: 0x4caa570
        private void OnTabChanged(Selection<BuilderUiTabControllerBase> self, BuilderUiTabControllerBase olditem, BuilderUiTabControllerBase newitem)
        {
            SetActive(newitem.Description.IsHideRoofButtonShown);
        }

        // PORTED_RVA: 0x4caa6e8
        public void SetActive(bool state)
        {
            if (Container.RootGo.activeSelf != state)
            {
                Container.RootGo.SetActive(state);
            }
        }

        // PORTED_RVA: 0x4caa708
        public void OnPointerUp(PointerEventData eventData)
        {
            Container.RootTransform.localScale = Vector3.one;
            ChangeState();
        }

        // PORTED_RVA: 0x4caa798
        public void OnPointerDown(PointerEventData eventData)
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x4caa788
        private void ChangeState()
        {
            _isVisible = !_isVisible;
            UpdateState();
        }

        // PORTED_RVA: 0x4caa820
        public void UpdateState()
        {
            Container.StateIcon.sprite = _isVisible ? Container.VisibleSprite : Container.InvisibleSprite;
            Container.StateIcon.SetNativeSize();
            _builderController.ShowRoof(_isVisible);
        }

        // PORTED_RVA: 0x4caa894
        public override void Dispose()
        {
            _currentTab.Selected -= OnTabChanged;
        }

        // PORTED_RVA: 0x4caa938
        public RoofButtonController()
        {
        }
    }
}
