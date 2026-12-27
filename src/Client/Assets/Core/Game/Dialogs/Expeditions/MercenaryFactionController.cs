// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenaryFactionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenaryFactionController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Expeditions.MercenaryRoleItemView _roleItem;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Manager.ModelViews.TooltipModelView _tooltipModelView;
        private global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryFractionDescription _description;
        // PORTED_RVA: 0x51947f4
        public void Init(global::Assets.Core.Manager.GameManager gameManager)
        {
            _manager = gameManager;
            _tooltipModelView = _manager.ModelView.TooltipModelView;
            Attach();
        }

        // PORTED_RVA: 0x5194914
        public void SetFaction(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryFractionDescription description)
        {
            _description = description;
            _roleItem.UpdateData(_manager.LoadManager.GetSprite(_description.Icon));
        }

        // PORTED_RVA: 0x5194970
        private void ShowTooltip()
        {
            if (_description == null)
            {
                return;
            }

            global::UnityEngine.RectTransform rect = (global::UnityEngine.RectTransform)_roleItem.transform;
            _tooltipModelView.ShowTooltip(
                _description.Name,
                _description.Description,
                rect.position,
                rect.rect.width * 0.5f * global::UnityEngine.Vector3.up);
        }

        // PORTED_RVA: 0x5194ac8
        private void HideTooltip()
        {
            if (_description == null)
            {
                return;
            }

            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5194844
        private void Attach()
        {
            _roleItem.OnPointerDownEvent += ShowTooltip;
            _roleItem.OnPointerUpEvent += HideTooltip;
        }

        // PORTED_RVA: 0x5194aec
        private void Detach()
        {
            _roleItem.OnPointerDownEvent -= ShowTooltip;
            _roleItem.OnPointerUpEvent -= HideTooltip;
        }

        // PORTED_RVA: 0x5194bbc
        public void Clear()
        {
            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5194bd4
        public void Dispose()
        {
            Detach();
            _tooltipModelView.HideTooltip();
            _roleItem.Dispose();
        }

        // PORTED_RVA: 0x5194c20
        public MercenaryFactionController() { }
    }
}
