// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.StartServerHybridActionReward
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using LdoeClient.Controllers;
using LdoeClient.Models;
using Models.HybridActions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class StartServerHybridActionReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        // PORTED_RVA: 0x472ea50
        private static readonly Dictionary<string, ServerHybridActionsIds> _serverActionsIds = new Descriptions<ServerHybridActionsIds>
        {
            { "consume_awarded_resource", ServerHybridActionsIds.ConsumeAwardedResource },
            { "generate_hybrid_reward", ServerHybridActionsIds.GenerateHybridReward },
            { "update_primitive_building", ServerHybridActionsIds.UpgradePrimitiveBuilding },
            { "get_start_mercenaries", ServerHybridActionsIds.GetStartMercenaries },
            { "apply_mercenary_tokens", ServerHybridActionsIds.ApplyMercenaryTokens },
            { "apply_mercenary_contract", ServerHybridActionsIds.ApplyMercenaryContract },
            { "start_battler_mission", ServerHybridActionsIds.StartBattlerMission },
            { "complete_battler_mission", ServerHybridActionsIds.CompleteBattlerMission },
            { "battler_regular_award", ServerHybridActionsIds.BattlerRegularAward },
            { "add_building", ServerHybridActionsIds.AddBuilding },
            { "remove_building", ServerHybridActionsIds.RemoveBuilding },
            { "move_building", ServerHybridActionsIds.MoveBuilding },
            { "start_workbench", ServerHybridActionsIds.StartWorkbench },
            { "stop_workbench", ServerHybridActionsIds.StopWorkbench },
            { "move_workbench_progress", ServerHybridActionsIds.WorkbenchMoveProgress },
            { "skip_workbench", ServerHybridActionsIds.SkipWorkbench },
            { "get_start_transport", ServerHybridActionsIds.GetStartTransport },
            { "grade_up_transport", ServerHybridActionsIds.GradeUpBattlerTransport },
            { "server_associated_stack_remove", ServerHybridActionsIds.ServerAssociatedStackRemove },
            { "set_drone_modules", ServerHybridActionsIds.SetDroneModules },
            { "cheat_add_mercenary_contracts", ServerHybridActionsIds.CheatAddContracts },
            { "cheat_add_mercenary_tokens", ServerHybridActionsIds.CheatAddTokens },
            { "cheat_add_transport", ServerHybridActionsIds.CheatAddTransport },
            { "cheat_set_hybrid_storage", ServerHybridActionsIds.CheatSetHybridStorage }
        };

        private readonly string _action;
        private readonly KeyValuePair<string, object>[] _args;
        private readonly KeyValuePair<string, IAmount>[] _amounts;
        private readonly string _clientAction;
        private readonly string _failClientAction;
        private readonly IReward _afterReward;

        // PORTED_RVA: 0x472decc
        public StartServerHybridActionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _action = descrNode.GetString("action", string.Empty);
            _args = RawNodeSnapshot.Snapshot(descrNode.TryGetNode("args"));
            _amounts = BuildAmounts(descrNode.TryGetNode("amounts"));
            _clientAction = descrNode.GetString("client_action", string.Empty);
            _failClientAction = descrNode.GetString("fail_client_action", string.Empty);
            _afterReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("after_reward"));
        }

        // PORTED_RVA: 0x472e730
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            InvokeActionAndAward(entity, arguments);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x472e7b8
        private async void InvokeActionAndAward(IEntity entity, IArguments arguments = null)
        {
            ISyncModels syncModels = entity.Context.SyncModels;
            IAbstractUserModel userModel = syncModels.UserModel;
            IAbstractUserModel userTempModel = syncModels.UserTempModel;
            HybridActionContext context = CreateContext();
            context.UpdateAmounts(entity, arguments);
            string guid = Guid.NewGuid().ToString();
            bool retry;
            bool isRight;
            long dataVersion;
            long tempDataVersion;
            do
            {
                dataVersion = userModel.DataVersion;
                tempDataVersion = userTempModel.DataVersion;
                Player player = entity.Context.Player;
                (IEither<IValue, IValue> response, bool canRetry) = await player.ServerCommandModel.AddAction(
                    new InvokeServerHybridActionCommand(entity.Context.Player, context, guid));
                _ = response.IsLeft;
                isRight = response.IsRight;
                retry = !isRight && canRetry;
                if (retry)
                {
                    await Task.Delay(100);
                }
            } while (retry);

            if (isRight)
            {
                while (userModel.DataVersion == dataVersion && userTempModel.DataVersion == tempDataVersion)
                {
                    await Task.Yield();
                }

                _afterReward.Award(entity, arguments);
            }
        }

        // PORTED_RVA: 0x472e890
        private HybridActionContext CreateContext()
        {
            IDictionary<string, object> serverActionArgs = RawNodeSnapshot.BuildReadOnlyDictionary(_args);
            if (_amounts.Length == 0)
            {
                return new HybridActionContext(_serverActionsIds[_action], EmptyRaw.Default, serverActionArgs, _clientAction, _failClientAction);
            }

            return new HybridActionContext(_serverActionsIds[_action], _amounts, serverActionArgs, _clientAction, _failClientAction);
        }

        // PORTED_RVA: 0x472e1bc
        private static KeyValuePair<string, IAmount>[] BuildAmounts(IDictionary<string, object> node)
        {
            if (node.Count == 0)
            {
                return Array.Empty<KeyValuePair<string, IAmount>>();
            }

            KeyValuePair<string, IAmount>[] result = new KeyValuePair<string, IAmount>[node.Count];
            int index = 0;
            foreach (KeyValuePair<string, object> pair in node)
            {
                result[index] = new KeyValuePair<string, IAmount>(pair.Key, global::Assets.Core.Factory.FactoryManager.Factory.Build<IAmount>(pair.Value));
                index++;
            }

            return result;
        }
    }
}
