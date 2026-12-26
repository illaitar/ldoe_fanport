// PORTED_CLASS: Assets.Core.Models.QuestsNew.GameEventHandlers.EquippedSetGameEventHandlerDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager.GameEvents;
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.QuestsNew.GameEventHandlers
{
    public sealed class EquippedSetGameEventHandlerDescription : TaskGameEventHandlerDescription
    {
        private readonly IAmount _incrementAmount;
        private readonly Dictionary<string, HashSet<string>>[] _possibleEquip;
        private readonly string _avatar;

        // PORTED_RVA: 0x5c7b75c
        public EquippedSetGameEventHandlerDescription(IDictionary<string, object> initNode)
            : base(initNode)
        {
            _incrementAmount = BuildTypedDescription<IAmount>(initNode.GetValue("increment_amount", 0));
            IList<IDictionary<string, object>> equipList = initNode.GetNodeList("possible_equip");
            _possibleEquip = new Dictionary<string, HashSet<string>>[equipList.Count];
            for (int i = 0; i < equipList.Count; i++)
            {
                _possibleEquip[i] = equipList[i].ToDictionary(node => node.Key, node => ParseSlotValues(node.Value));
            }
            _avatar = initNode.GetString("avatar", string.Empty);
        }

        // PORTED_RVA: 0x5c7bc74
        public override void Execute(TaskModel taskModel, IPlayer player, IArguments arguments)
        {
            double value = _incrementAmount.Generate(player, arguments);
            taskModel.IncrementTaskCounter((int)value, taskModel.Description.ForceIncrement);
        }

        // PORTED_RVA: 0x5c7bddc
        public override bool CheckParameters(IGameEventData data)
        {
            if (data is EquippedSetEventData eventData && eventData.AvatarId == _avatar)
            {
                for (int i = 0; i < _possibleEquip.Length; i++)
                {
                    if (CheckEquip(_possibleEquip[i], eventData.EquippedItems))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5c7c23c
        public override bool TryExecuteByCurrentState(TaskModel taskModel, IPlayer player, IArguments arguments)
        {
            CharacterModel character = player.Character;
            if (character != null && character.AvatarDescription.Id == _avatar)
            {
                for (int i = 0; i < _possibleEquip.Length; i++)
                {
                    if (CheckEquip(_possibleEquip[i], character.TaggedEquip))
                    {
                        Execute(taskModel, player, arguments);
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5c7c7c4
        private static HashSet<string> ParseSlotValues(object value)
        {
            if (value is IEnumerable enumerable)
            {
                HashSet<string> result = new HashSet<string>();
                foreach (object item in enumerable)
                {
                    result.Add(item.CastTo<string>());
                }
                return result;
            }

            return new HashSet<string>(1) { value.ToString() };
        }

        // PORTED_RVA: 0x5c7beac
        private static bool CheckEquip(IDictionary<string, HashSet<string>> possibleEquip, IDictionary<string, string> existEquip)
        {
            foreach (KeyValuePair<string, HashSet<string>> kv in possibleEquip)
            {
                if (!existEquip.TryGetValue(kv.Key, out string equipped) || !kv.Value.Contains(equipped))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x5c7c3a0
        private static bool CheckEquip(IDictionary<string, HashSet<string>> possibleEquip, IDictionary<string, TagInventoryCell> taggedEquip)
        {
            foreach (KeyValuePair<string, HashSet<string>> kv in possibleEquip)
            {
                if (!taggedEquip.TryGetValue(kv.Key, out TagInventoryCell cell) || cell.Stack == null || !kv.Value.Contains(cell.Stack.Id))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
