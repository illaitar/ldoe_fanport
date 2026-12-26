// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationConditionController
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Rooms;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class FurnitureSpecializationConditionController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private FurnitureSpecializationConditionContainer _container;
        private GameManager _manager;
        private FurnitureSpecializationConditionDescription _description;
        private TooltipModelView _tooltipModelView;
        private IRoom _room;

        // PORTED_RVA: 0x51784cc
        public void Init(GameManager manager, IRoom room)
        {
            _manager = manager;
            _tooltipModelView = manager.ModelView.TooltipModelView;
            _room = room;
        }

        // PORTED_RVA: 0x5178520
        public void Show(FurnitureSpecializationConditionDescription description, bool isActive)
        {
            if (description == null)
            {
                return;
            }
            _description = description;
            _container.SetActive(true);
            _container.SetImage(_manager.LoadManager.GetSprite(_description.Icon));
            _container.SetName(_description.Name);
            _container.SetState(isActive ? 1 : 2);
            Arguments args = new Arguments(_manager.EntityContext.Arguments);
            args.AddObject("room", _room);
            double current = _description.CurrentAmount.Generate(_manager.Player, args);
            double max = _description.MaxAmount.Generate(_manager.Player, args);
            _container.SetAmount(current, max);
        }

        // PORTED_RVA: 0x51787f4
        public void Hide()
        {
            _container.SetActive(false);
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x517883c
        public void OnPointerDown(PointerEventData eventData)
        {
            if (_description == null)
            {
                return;
            }
            Vector3 position = transform.position;
            Rect rect = ((RectTransform)transform).rect;
            _tooltipModelView.ShowTooltip(_description.NotificationLabel, _description.NotificationDescription, position, Vector3.up * rect.height * 0.5f);
        }

        // PORTED_RVA: 0x51789c0
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x51789ec
        public override void Dispose()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5178a18
        public FurnitureSpecializationConditionController()
        {
        }
    }
}
