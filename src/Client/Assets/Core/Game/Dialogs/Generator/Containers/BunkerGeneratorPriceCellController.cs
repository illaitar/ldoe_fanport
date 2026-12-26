// PORTED_CLASS: Assets.Core.Game.Dialogs.Generator.Containers.BunkerGeneratorPriceCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle.Gui.Tooltip;
using Assets.Core.Manager;
using Assets.Core.Models.Generator;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Users;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Generator.Containers
{
    public class BunkerGeneratorPriceCellController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        public BunkerGeneratorPriceCellContainer Container;
        private GameManager _manager;
        private ObjectPriceView _view;
        private InventoryStackView _stackView;
        private TooltipParams _params;

        // PORTED_RVA: 0x5176bbc
        public void Init(GameManager manager, ObjectPriceView viewDesciption)
        {
            _manager = manager;
            _view = viewDesciption;
        }

        // PORTED_RVA: 0x5176bec
        public bool CheckRequired(Player player)
        {
            return player.Character.Inventories.CheckStackAmount(_view.StackId, _view.Amount);
        }

        // PORTED_RVA: 0x5176cc0
        public void Show(Player player)
        {
            Container.Cell.SetActive(true);
            _stackView = _manager.References.InventoryStackViews[_view.StackId];
            Container.Image.sprite = _manager.LoadManager.GetSprite(_stackView.Sprite);
            Container.Image.SetNativeSize();
            _params = new TooltipParams
            {
                Caption = LocalizationManager.GetTermTranslation(_stackView.Name),
                Offset = Vector3.zero,
                Position = Container.Transform.position,
                Text = LocalizationManager.GetTermTranslation(_stackView.Description)
            };
            string enoughText = string.Format("{0}/{1}", player.Character.Inventories.GetStackAmount(_view.StackId), _view.Amount);
            string notEnoughText = string.Format("<color=#c83223>{0}</color>/{1}", player.Character.Inventories.GetStackAmount(_view.StackId), _view.Amount);
            Container.Count.text = CheckRequired(player) ? enoughText : notEnoughText;
        }

        // PORTED_RVA: 0x51777b0
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x51777b4
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x51777e0
        public void OnPointerDown(PointerEventData eventData)
        {
            _params.Position = Container.Transform.position;
            _manager.ModelView.TooltipModelView.ShowTooltip(_stackView.Name, _stackView.Description, Container.Transform.position, Vector3.zero);
        }

        // PORTED_RVA: 0x51778dc
        public BunkerGeneratorPriceCellController()
        {
        }
    }
}
