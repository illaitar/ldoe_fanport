// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryFractionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class MercenaryFractionController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform container;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Barracks.MercenaryFractionItemView prefab;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.MercenaryFractionItemView> _cells = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.MercenaryFractionItemView>();
        private global::Assets.Core.Manager.GameManager _gameManager;
        private global::Assets.Core.Manager.ModelViews.TooltipModelView _tooltipModelView;

        // PORTED_RVA: 0x52b5f9c
        public void Init(global::Assets.Core.Manager.GameManager gameManager)
        {
            _gameManager = gameManager;
            _tooltipModelView = _gameManager.ModelView.TooltipModelView;
            Clear();
        }

        // PORTED_RVA: 0x52b91e4
        public void SetFraction(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryFractionDescription description)
        {
            var view = global::UnityEngine.Object.Instantiate(prefab, container);
            view.UpdateData(_gameManager, description);
            view.OnPointerDownEvent += () =>
            {
                var rectTransform = (global::UnityEngine.RectTransform)view.transform;
                _tooltipModelView.ShowTooltip(description.Name, description.Description, rectTransform.position, global::UnityEngine.Vector3.up * (rectTransform.rect.height * 0.5f));
            };
            view.OnPointerUpEvent += () =>
            {
                _tooltipModelView.HideTooltip();
            };
            _cells.Add(view);
        }

        // PORTED_RVA: 0x52b9010
        public void Clear()
        {
            _tooltipModelView.HideTooltip();
            foreach (var cell in _cells)
            {
                cell.Dispose();
                global::UnityEngine.Object.Destroy(cell.gameObject);
            }
            _cells.Clear();
        }

        // PORTED_RVA: 0x52ba460
        public void Dispose()
        {
            Clear();
        }

        // PORTED_RVA: 0x52bc288
        public MercenaryFractionController() { }
    }
}
