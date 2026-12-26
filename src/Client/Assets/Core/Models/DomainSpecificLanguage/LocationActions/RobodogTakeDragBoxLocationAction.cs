// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RobodogTakeDragBoxLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class RobodogTakeDragBoxLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private const float TransferDelay = 0.25f;
        private const float TotalDuration = 1.2f;
        private readonly BattleContext _context;
        private readonly CharacterModel _characterModel;
        private double _timer;
        private bool _transferred;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45978b0
            get => _characterModel;
        }

        public CharacterModel Robodog
        {
            // PORTED_RVA: 0x45978b8
            get => _context.Player.RobodogModel.CharacterModel;
        }

        // PORTED_RVA: 0x45978e4
        public RobodogTakeDragBoxLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _characterModel = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x45979bc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45979c0
        protected override void OnStart()
        {
            CharacterModel robodog = Robodog;
            if (robodog != null)
            {
                Vector3 direction = (robodog.Position - _characterModel.Position).normalized;
                _characterModel.SetRotation(direction.RotationVector(), true);
            }

            _characterModel.States.Deactivate("default");
            _characterModel.States.Activate("busy");
            _characterModel.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x4597cd8
        public override void Update(double deltaTime)
        {
            _characterModel.ClearDpadSpeed();
            _timer += deltaTime;
            if (!_transferred && _timer >= TransferDelay)
            {
                _transferred = true;
                TransferDragBox();
            }

            if (_timer >= TotalDuration)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4597d94
        private void TransferDragBox()
        {
            CharacterModel robodog = Robodog;
            if (robodog == null)
            {
                return;
            }

            foreach (IInventoryCell cell in _characterModel.DragBox.Cells.ToList())
            {
                if (cell.IsEmpty())
                {
                    continue;
                }

                IInventoryStack stack = cell.Stack;
                if (robodog.DragBox.CanPlace(stack))
                {
                    cell.Clear();
                    robodog.DragBox.Add(stack);
                }
            }
        }

        // PORTED_RVA: 0x45981b4
        protected override void Completed()
        {
            base.Completed();
            _characterModel.States.Activate("default");
            _characterModel.States.Deactivate("busy");
        }

        // PORTED_RVA: 0x459832c
        protected override void Disposed()
        {
        }
    }
}
