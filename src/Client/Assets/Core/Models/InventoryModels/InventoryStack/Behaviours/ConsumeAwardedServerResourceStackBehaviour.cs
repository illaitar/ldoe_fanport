// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.Behaviours.ConsumeAwardedServerResourceStackBehaviour
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.HybridActions;
using Models.Resources;

namespace Assets.Core.Models.InventoryModels.InventoryStack.Behaviours
{
    public class ConsumeAwardedServerResourceStackBehaviour : InventoryStackBehaviourDescription<IInventoryStack>
    {
        private EntityContext _entityContext;
        private readonly HybridActionContext _hybridActionContext;
        private IEntity _entity;
        private readonly string _clientAction;
        private readonly string _failClientAction;
        private readonly IDictionary<string, object> _args;
        private readonly IDictionary<string, object> _amounts;

        // PORTED_RVA: 0x5daa828
        public ConsumeAwardedServerResourceStackBehaviour(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _args = descrNode.TryGetNode("args");
            _amounts = descrNode.TryGetNode("amounts");
            _clientAction = descrNode.GetString("client_action", "");
            _failClientAction = descrNode.GetString("fail_client_action", "");
            _hybridActionContext = new HybridActionContext(ServerHybridActionsIds.ConsumeAwardedResource, _amounts, _args, _clientAction, _failClientAction);
        }

        // PORTED_RVA: 0x5daa9f8
        protected override void OnInit(IEntity entity, IInventoryStack stack)
        {
            _entity = entity;
            _entityContext = entity.Context;
            stack.Changed += OnStackChanged;
        }

        // PORTED_RVA: 0x5daab7c
        protected override void OnUpdate(EntityContext context, IInventoryCell inventoryCell, IInventoryStack stack, double deltaTime)
        {
        }

        // PORTED_RVA: 0x5daab80, 0x5daad3c
        private async void OnStackChanged(IInventoryStack stack)
        {
            if (stack.AdditionalData.GetBool("server_consumed", false))
            {
                return;
            }
            string resourceId = _hybridActionContext.ServerActionArgs.GetString("resource", "");
            if (!_entityContext.SyncModels.UserModel.Resources.TryGetValue(resourceId, out Framework.Legacy.Ecs.Resource.IResource serverResource))
            {
                return;
            }
            if (!(serverResource is ConsumableRewardResource consumableRewardResource))
            {
                return;
            }
            (_, long availableRewardAmount) = consumableRewardResource.GetResourceState();
            if (availableRewardAmount == 0)
            {
                stack.AdditionalData["server_consumed"] = true;
                return;
            }
            string actionGuid = Guid.NewGuid().ToString();
            bool isRight;
            bool needRetry;
            do
            {
                _hybridActionContext.UpdateAmounts(_entity, null);
                (IEither<IValue, IValue> result, bool canRetry) = await _entityContext.Player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(_entityContext.Player, _hybridActionContext, actionGuid));
                _ = result.IsLeft;
                isRight = result.IsRight;
                needRetry = !isRight && canRetry;
                if (needRetry)
                {
                    await Task.Delay(30);
                }
            }
            while (needRetry);
            stack.AdditionalData["server_consumed"] = isRight;
        }

        // PORTED_RVA: 0x5daac48
        protected override void OnDispose(IEntity entity, IInventoryStack stack)
        {
            stack.Changed -= OnStackChanged;
        }
    }
}
