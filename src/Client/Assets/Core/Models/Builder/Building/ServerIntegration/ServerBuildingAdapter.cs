// PORTED_CLASS: Assets.Core.Models.Builder.Building.ServerIntegration.ServerBuildingAdapter
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.HybridActions;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder.Building.ServerIntegration
{
    public class ServerBuildingAdapter : IServerBuildingAdapter
    {
        private readonly IPrice _stashPrice;

        // PORTED_RVA: 0x5ee7668
        public ServerBuildingAdapter(IDictionary<string, object> node)
        {
            IDictionary<string, object> stashPriceNode = node.TryGetNode("stash_price");
            _stashPrice = stashPriceNode.Count == 0
                ? new ImpossiblePrice(stashPriceNode)
                : FactoryManager.Factory.Build<IPrice>(stashPriceNode.GetString("type", string.Empty), stashPriceNode);
        }

        // PORTED_RVA: 0x5efbbb4
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> UpgradeOnServer(EntityContext context, IServerBuildCommandContext buildContext)
        {
            Dictionary<string, object> serverArgs = new Dictionary<string, object>
            {
                { "guid", buildContext.BuildingGuid },
                { "grid", context.Location.Description.Id },
                { "x", buildContext.X },
                { "y", buildContext.Y },
                { "building_id", buildContext.BuildingId }
            };
            HybridActionContext actionContext = new HybridActionContext(ServerHybridActionsIds.UpgradePrimitiveBuilding, EmptyRaw.Default, serverArgs, string.Empty, string.Empty);
            IEither<IValue, IValue> result = (await context.Player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(context.Player, actionContext))).Item1;
            return result.IsLeft
                ? ((IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft), false)
                : (new Right<IValue, IValue>(result.AsRight), false);
        }

        // PORTED_RVA: 0x5efbc9c
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> ReplaceOnServer(EntityContext context, IServerBuildCommandContext buildContext)
        {
            Dictionary<string, object> serverArgs = new Dictionary<string, object>
            {
                { "guid", buildContext.BuildingGuid },
                { "grid", context.Location.Description.Id },
                { "x", buildContext.X },
                { "y", buildContext.Y },
                { "building", buildContext.BuildingId }
            };
            HybridActionContext actionContext = new HybridActionContext(ServerHybridActionsIds.ReplaceBuilding, EmptyRaw.Default, serverArgs, string.Empty, string.Empty);
            IEither<IValue, IValue> result = (await context.Player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(context.Player, actionContext))).Item1;
            return result.IsLeft
                ? ((IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft), false)
                : (new Right<IValue, IValue>(result.AsRight), false);
        }

        // PORTED_RVA: 0x5efbd84
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> BuildOnServer(EntityContext context, IServerBuildCommandContext buildContext)
        {
            Dictionary<string, object> serverArgs = new Dictionary<string, object>
            {
                { "guid", buildContext.BuildingGuid },
                { "grid", context.Location.Description.Id },
                { "x", buildContext.X },
                { "y", buildContext.Y },
                { "rotation", buildContext.Rotation },
                { "building", buildContext.BuildingId },
                { "grade", buildContext.Grade },
                { "build_type", (int)GetBuildType(context) }
            };
            HybridActionContext actionContext = new HybridActionContext(ServerHybridActionsIds.AddBuilding, EmptyRaw.Default, serverArgs, string.Empty, string.Empty);
            IEither<IValue, IValue> result = (await context.Player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(context.Player, actionContext))).Item1;
            return result.IsLeft
                ? ((IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft), false)
                : (new Right<IValue, IValue>(result.AsRight), false);
        }

        // PORTED_RVA: 0x5efbe80
        private BuildType GetBuildType(EntityContext context)
        {
            return _stashPrice.Check(context.Player, context.Arguments) ? BuildType.ByStash : BuildType.ByPrice;
        }

        // PORTED_RVA: 0x5efbf60
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> MoveOnServer(EntityContext context, IServerBuildCommandContext buildContext)
        {
            Dictionary<string, object> serverArgs = new Dictionary<string, object>
            {
                { "guid", buildContext.BuildingGuid },
                { "grid", context.Location.Description.Id },
                { "x", buildContext.X },
                { "y", buildContext.Y },
                { "new_x", buildContext.DestinationX },
                { "new_y", buildContext.DestinationY },
                { "new_rotation", buildContext.Rotation },
                { "building", buildContext.BuildingId }
            };
            HybridActionContext actionContext = new HybridActionContext(ServerHybridActionsIds.MoveBuilding, EmptyRaw.Default, serverArgs, string.Empty, string.Empty);
            IEither<IValue, IValue> result = (await context.Player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(context.Player, actionContext))).Item1;
            return result.IsLeft
                ? ((IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft), false)
                : (new Right<IValue, IValue>(result.AsRight), false);
        }

        // PORTED_RVA: 0x5efc048
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> RemoveOnServer(EntityContext context, IServerBuildCommandContext buildContext)
        {
            Dictionary<string, object> serverArgs = new Dictionary<string, object>
            {
                { "guid", buildContext.BuildingGuid },
                { "grid", context.Location.Description.Id },
                { "x", buildContext.X },
                { "y", buildContext.Y },
                { "building", buildContext.BuildingId }
            };
            HybridActionContext actionContext = new HybridActionContext(ServerHybridActionsIds.RemoveBuilding, EmptyRaw.Default, serverArgs, string.Empty, string.Empty);
            IEither<IValue, IValue> result = (await context.Player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(context.Player, actionContext))).Item1;
            return result.IsLeft
                ? ((IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft), false)
                : (new Right<IValue, IValue>(result.AsRight), false);
        }

        // PORTED_RVA: 0x5efc130
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> UnsetOnServer(EntityContext context, IServerBuildCommandContext buildContext)
        {
            Dictionary<string, object> serverArgs = new Dictionary<string, object>
            {
                { "guid", buildContext.BuildingGuid },
                { "grid", context.Location.Description.Id },
                { "x", buildContext.X },
                { "y", buildContext.Y },
                { "building", buildContext.BuildingId }
            };
            HybridActionContext actionContext = new HybridActionContext(ServerHybridActionsIds.UnsetBuilding, EmptyRaw.Default, serverArgs, string.Empty, string.Empty);
            IEither<IValue, IValue> result = (await context.Player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(context.Player, actionContext))).Item1;
            return result.IsLeft
                ? ((IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft), false)
                : (new Right<IValue, IValue>(result.AsRight), false);
        }
    }
}
