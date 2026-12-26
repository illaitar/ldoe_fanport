// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.TransportDragBoxChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class TransportDragBoxChecker : LocationObjectCheckerBase
    {
        private const string BusyUseStr = "drag_box_notify_wrong_place";
        private readonly Dictionary<string, string> _exceptions;

        // PORTED_RVA: 0x606883c
        public TransportDragBoxChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _exceptions = descrNode.GetDictionaryStringString("exceptions");
        }

        // PORTED_RVA: 0x60688b8
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            TransportModel transport = ((TransportUsePointModel)target).TransportModel;
            if (character.DragBox.IsEmpty())
            {
                return true;
            }
            foreach (IInventoryCell cell in character.DragBox.Cells)
            {
                if (!cell.IsEmpty() && !_exceptions.ContainsKey(cell.Stack.Id) && !CheckTransportDragBoxSlot(cell.Stack, transport))
                {
                    return true;
                }
            }
            foreach (IInventoryCell cell in character.DragBox.Cells)
            {
                if (!cell.IsEmpty())
                {
                    string term = _exceptions.TryGetValue(cell.Stack.Id, out string exceptionTerm) ? exceptionTerm : BusyUseStr;
                    AddSimpleNotificationToReasoner(reasoner, LocalizationManager.GetTermTranslation(term, true, 0, true, false, null, null, true), 1000, "bad");
                    break;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x60693e0
        private bool CheckTransportDragBoxSlot(IInventoryStack stack, TransportModel transport)
        {
            return !transport.DragBoxInventories.CanPlace(stack);
        }
    }
}
