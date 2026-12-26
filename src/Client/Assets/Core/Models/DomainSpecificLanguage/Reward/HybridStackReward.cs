// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.HybridStackReward
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using LdoeClient.Models;
using Models.HybridActions;
using Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class HybridStackReward : Reward, IStackReward, IReward, ITyped
    {
        private readonly HybridActionContext _hybridActionContext;
        private readonly string _stackId;
        private readonly IInventoriesGetter _inventoriesGetter;
        private readonly KeyValuePair<string, object>[] _stackInitNode;
        private readonly string _clientAction;
        private readonly string _failClientAction;

        // PORTED_RVA: 0x46f51f4
        public string Stack => _stackId;

        // PORTED_RVA: 0x46f51fc
        public HybridStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stackId = descrNode.GetString("stack_id", string.Empty);
            _stackInitNode = RawNodeSnapshot.Snapshot(descrNode.TryGetNode("stack_init_node"));
            _clientAction = descrNode.GetString("client_action", string.Empty);
            _failClientAction = descrNode.GetString("fail_client_action", string.Empty);
            _inventoriesGetter = BuildTypedDescription<IInventoriesGetter>(descrNode.TryGetNode("inventories_getter"));
            Dictionary<string, object> args = new Dictionary<string, object>();
            args.Add("resource", _stackId);
            _hybridActionContext = new HybridActionContext(ServerHybridActionsIds.ConsumeAwardedResource, Consts.EmptyNode, args, _clientAction, _failClientAction);
        }

        // PORTED_RVA: 0x46f54a4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            InvokeActionAndAward(entity, arguments);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46f5530
        private async void InvokeActionAndAward(IEntity entity, IArguments arguments = null)
        {
            int count = GetServerConsumableRewardResourceCount(_stackId, entity);
            if (count == 0)
            {
                return;
            }
            IUserModel userModel = entity.Context.SyncModels.UserModel;
            IUserTempModel userTempModel = entity.Context.SyncModels.UserTempModel;
            HybridActionContext actionContext = _hybridActionContext.Clone();
            actionContext.UpdateAmounts(entity, arguments);
            string actionGuid = Guid.NewGuid().ToString();
            long userDataVersion = 0;
            long tempDataVersion = 0;
            bool repeat;
            bool isRight;
            do
            {
                userDataVersion = userModel.DataVersion;
                tempDataVersion = userTempModel.DataVersion;
                Player player = entity.Context.Player;
                (IEither<IValue, IValue> result, bool needRetry) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, actionContext, actionGuid));
                _ = result.IsLeft;
                isRight = result.IsRight;
                repeat = !isRight && needRetry;
                if (repeat)
                {
                    await Task.Delay(100);
                }
            }
            while (repeat);
            if (isRight)
            {
                await AsyncExtensions.WaitForConditionAsync(() => userDataVersion != userModel.DataVersion || tempDataVersion != userTempModel.DataVersion);
                List<IInventoryStack> stacks = InventoryExtensions.BuildStacks(_stackId, RawNodeSnapshot.BuildMutableDictionary(_stackInitNode), count).ToList();
                SetStacksToInventories(entity, stacks);
            }
        }

        // PORTED_RVA: 0x46f5610
        private int GetServerConsumableRewardResourceCount(string resourceId, IEntity entity)
        {
            if (entity.Context.SyncModels.UserModel.Resources.TryGetValue(resourceId, out Framework.Legacy.Ecs.Resource.IResource resource))
            {
                if (resource is ConsumableRewardResource consumable)
                {
                    return (int)consumable.GetResourceState().Item2;
                }
            }
            return 0;
        }

        // PORTED_RVA: 0x46f5894
        private void SetStacksToInventories(IEntity entity, List<IInventoryStack> stacks)
        {
            foreach (CommonInventoriesContext inventoriesContext in _inventoriesGetter.GetInventories(entity))
            {
                for (int i = stacks.Count - 1; i >= 0; i--)
                {
                    IInventoryStack stack = stacks[i];
                    int totalAmount = stack.GetAmount();
                    var addResult = inventoriesContext.Inventories.Add(stack);
                    int restAmount = totalAmount - addResult.AddedCount;
                    if (restAmount == 0)
                    {
                        stacks.RemoveAt(i);
                    }
                    else
                    {
                        stack.SetAmount(restAmount);
                    }
                }
                if (stacks.Count == 0)
                {
                    break;
                }
            }
        }
    }
}
