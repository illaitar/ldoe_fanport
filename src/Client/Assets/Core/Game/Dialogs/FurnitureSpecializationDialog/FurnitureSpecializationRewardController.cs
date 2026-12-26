// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationRewardController
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class FurnitureSpecializationRewardController : ControllerBase
    {
        [SerializeField]
        private FurnitureSpecializationRewardContainer _container;
        private GameManager _manager;
        private FurnitureSpecializationRewardDescription _description;
        private TooltipModelView _tooltipModelView;

        // PORTED_RVA: 0x517b3b4
        public void Init(GameManager manager)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _tooltipModelView = manager.ModelView.TooltipModelView;
            Attach();
        }

        // PORTED_RVA: 0x517baf4
        private void Attach()
        {
            _container.PointerDown += OnPointerDown;
            _container.PointerUp += OnPointerUp;
        }

        // PORTED_RVA: 0x517bbd8
        private void Detach()
        {
            _container.PointerDown -= OnPointerDown;
            _container.PointerUp -= OnPointerUp;
        }

        // PORTED_RVA: 0x517b420
        public void Show(FurnitureSpecializationRewardDescription description)
        {
            if (description == null)
            {
                return;
            }
            _description = description;
            _container.SetActive(true);
            _container.SetImage(_manager.LoadManager.GetSprite(_description.Icon));
            _container.SetRecipeBackground(_description.IsRecipe);
            _container.SetAmount(_description.Amount);
        }

        // PORTED_RVA: 0x517b4e8
        public void Hide()
        {
            _container.SetActive(false);
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x517bcbc
        private void OnPointerDown(Vector3 position, Vector3 offset)
        {
            if (_description == null)
            {
                return;
            }
            _tooltipModelView.ShowTooltip(_description.NotificationLabel, _description.NotificationDescription, position, offset);
        }

        // PORTED_RVA: 0x517bce8
        private void OnPointerUp()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x517bd14
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _manager.ModelView.TooltipModelView.HideTooltip();
            Detach();
        }

        // PORTED_RVA: 0x517bd64
        public FurnitureSpecializationRewardController()
        {
        }
    }
}
