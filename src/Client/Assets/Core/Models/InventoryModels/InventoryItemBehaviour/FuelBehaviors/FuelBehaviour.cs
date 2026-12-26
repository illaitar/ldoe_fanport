using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour.FuelBehaviors
{
    public abstract class FuelBehaviour : IFuelBehaviour
    {
        protected IInventoryStack _stack;
        protected string _outStackId;
        protected bool _ignore_empty_space;
        protected IRequirement _requirement;
        protected IReward _reward;

        protected FuelBehaviour(IDictionary<string, object> descrNode, IInventoryStack stack)
        {
            _stack = stack;
            _outStackId = descrNode.GetString("out_stack", "");
            _ignore_empty_space = descrNode.GetBool("ignore_empty_space");
            IDictionary<string, object> reqNode = descrNode.GetNode("requirement");
            _requirement = FactoryManager.Factory.Build<IRequirement>(
                reqNode.GetString("type", ""),
                new object[] { reqNode });
            IDictionary<string, object> rewardNode = descrNode.GetNode("reward");
            _reward = FactoryManager.Factory.Build<IReward>(
                rewardNode.GetString("type", ""),
                new object[] { rewardNode });
        }

        public bool Check(Player selfPlayer, TransportModel transportModel = null, int count = 1, IArguments arguments = null)
        {
            IEntity entity = (IEntity)transportModel ?? selfPlayer;
            if (!_requirement.Check(entity, arguments))
            {
                return false;
            }
            if (string.IsNullOrEmpty(_outStackId) || _ignore_empty_space)
            {
                return true;
            }
            InventoryStackDescription descr = selfPlayer.References.InventoryStacks[_outStackId];
            IInventoryStack outStack = FactoryManager.Factory.Build<IInventoryStack>(
                descr.Type,
                new object[] { _outStackId, descr, new Dictionary<string, object>() });
            outStack.ChangeAmount(count);
            IInventories characterInventories = selfPlayer.Character.Inventories;
            int freeCells = 0;
            bool canPlaceAll = false;
            if (transportModel != null)
            {
                IInventories transportInventories = transportModel.Inventories;
                freeCells = transportInventories.FreeCellsCount(outStack);
                canPlaceAll = transportInventories.CanPlaceAll(outStack);
            }
            freeCells += characterInventories.FreeCellsCount(outStack);
            if (!canPlaceAll)
            {
                canPlaceAll = characterInventories.CanPlaceAll(outStack);
            }
            return freeCells > 0 || canPlaceAll;
        }

        public bool Use(Player selfPlayer, TransportModel transportModel = null, int count = 1, IArguments arguments = null)
        {
            if (!Check(selfPlayer, transportModel, count, arguments))
            {
                return false;
            }
            _stack.ChangeAmount(-count);
            IEntity entity = (IEntity)transportModel ?? selfPlayer;
            if (!string.IsNullOrEmpty(_outStackId))
            {
                InventoryStackDescription descr = selfPlayer.References.InventoryStacks[_outStackId];
                IInventoryStack outStack = FactoryManager.Factory.Build<IInventoryStack>(
                    descr.Type,
                    new object[] { _outStackId, descr, new Dictionary<string, object>() });
                outStack.ChangeAmount(count);
                if (transportModel != null)
                {
                    if (!transportModel.Inventories.Add(outStack).Result)
                    {
                        selfPlayer.Character.Inventories.Add(outStack);
                    }
                }
                else
                {
                    selfPlayer.Character.Inventories.Add(outStack);
                }
            }
            _reward.Award(entity);
            OnUse(entity, count, arguments);
            return true;
        }

        protected virtual void OnUse(IEntity entity, int count, IArguments arguments = null)
        {
        }
    }
}
