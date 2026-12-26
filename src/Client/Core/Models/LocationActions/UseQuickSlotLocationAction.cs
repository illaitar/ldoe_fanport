// PORTED_CLASS: Core.Models.LocationActions.UseQuickSlotLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Users.LocationObject;

namespace Core.Models.LocationActions
{
    public class UseQuickSlotLocationAction : LocationObjectAction<UseQuickSlotLocationActionDescription>
    {
        private readonly CharacterModel _characterModel;
        private readonly TagInventoryCell _equipInventoryCell;

        // PORTED_RVA: 0x570bff4
        // PORTED_RVA: 0x570c090
        public event Action OnUse;

        // PORTED_RVA: 0x570c12c
        // PORTED_RVA: 0x570c1c8
        public event Action OnEquip;

        // PORTED_RVA: 0x570c264
        public InventoryStackView InventoryStackView { get; }

        // PORTED_RVA: 0x570c26c
        public UseQuickSlotLocationAction(
            UseQuickSlotLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target) : base(description, context, owner, target)
        {
            _characterModel = (CharacterModel)owner;
            _equipInventoryCell = _characterModel.TaggedEquip[description.Slot];
            InventoryStackView = _context.References.InventoryStackViews[_equipInventoryCell.Stack.Id];
        }

        // PORTED_RVA: 0x570c450
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x570c454
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x570c458
        public override void Update(double deltaTime)
        {
            if (InventoryStackView.UseBehaviour == "equip")
            {
                Equip();
            }

            if (!_equipInventoryCell.IsEmpty())
            {
                Arguments arguments = new Arguments();
                arguments.AddEntity("character", _characterModel);
                arguments.AddEntity("location", _context.LocationModel);

                if (_equipInventoryCell.Stack.GetDescription().Useable
                    && _equipInventoryCell.Stack.GetDescription().UseBehaviour.Check(_context.Player, arguments))
                {
                    _equipInventoryCell.Stack.GetDescription().UseBehaviour.Use(
                        _context.Player,
                        _context.LocationModel,
                        _characterModel,
                        _characterModel.Equip,
                        _context.References,
                        _equipInventoryCell.Stack);
                    CallUse();
                }
            }

            Complete();
        }

        // PORTED_RVA: 0x570c840
        private void Equip()
        {
            if (_equipInventoryCell.Stack == null)
            {
                return;
            }

            ValueTuple<bool, int, int> target = FindEquipInventoryCell(_equipInventoryCell.Stack);
            if (!target.Item1)
            {
                return;
            }

            IInventories equip = _context.Player.Character.Equip;
            equip.DragItemTo(0, int.Parse(_equipInventoryCell.Id), equip, target.Item2, target.Item3);
            CallEquip();
        }

        // PORTED_RVA: 0x570c99c
        private ValueTuple<bool, int, int> FindEquipInventoryCell(IInventoryStack inventoryStack)
        {
            HashSet<string> quickTags = new HashSet<string> { "quick", "second_quick" };

            for (int i = 0; i < _context.Player.Character.Equip.InventoryParts.Count; i++)
            {
                IInventory part = _context.Player.Character.Equip.InventoryParts[i];
                for (int j = 0; j < part.Cells.Count; j++)
                {
                    if (part.Cells[j] is TagInventoryCell tagCell && inventoryStack.GetDescription().Tags.Contains(tagCell.Tag))
                    {
                        if (quickTags.Contains(tagCell.Tag) && quickTags.Contains(_equipInventoryCell.Tag))
                        {
                            return (false, -1, -1);
                        }

                        return (true, i, j);
                    }
                }
            }

            return (false, -1, -1);
        }

        // PORTED_RVA: 0x570c980
        private void CallUse()
        {
            OnUse?.Invoke();
        }

        // PORTED_RVA: 0x570cec8
        private void CallEquip()
        {
            OnEquip?.Invoke();
        }

        // PORTED_RVA: 0x570cee4
        protected override void Disposed()
        {
        }
    }
}
