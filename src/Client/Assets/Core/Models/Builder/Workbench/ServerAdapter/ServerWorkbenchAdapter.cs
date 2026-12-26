// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.ServerAdapter.ServerWorkbenchAdapter
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using LdoeClient.Models;
using Models.Extensions;
using Models.HybridActions;
using Models.Message;
using Models.Model.PrimitiveBuilder;
using Models.Model.PrimitiveBuilder.PrimitiveWorkbenches;
using Models.Model.PrimitiveBuilder.PrimitiveWorkbenches.Recipes;
using Models.Unit;

namespace Assets.Core.Models.Builder.Workbench.ServerAdapter
{
    public class ServerWorkbenchAdapter : IServerWorkbenchAdapter
    {
        private const int ServerTimeAberration = 5;
        private const int RepeatTimes = 6;
        private const int StartRequestTimeGap = 100;

        private IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> _stopProcess;
        private IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> _startProcess;
        private IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> _moveProcess;

        // PORTED_RVA: 0x5ea6c68
        public ServerWorkbenchAdapter()
        {
            Awaiter<ValueTuple<IEither<IValue, IValue>, bool>> awaiter =
                new Awaiter<ValueTuple<IEither<IValue, IValue>, bool>>();
            _moveProcess = awaiter;
            _startProcess = awaiter;
            _stopProcess = awaiter;
            awaiter.Complete(new ValueTuple<IEither<IValue, IValue>, bool>(
                global::Models.Extensions.ValueExtensions.Consts.EmptyRight, false));
        }

        // PORTED_RVA: 0x5ea9c88
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> Start(
            EntityContext context,
            IServerWorkbenchCommandContext buildContext)
        {
            await WaitForCompletion();
            _startProcess = Repeat(() => InnerStart(context, buildContext), RepeatTimes, StartRequestTimeGap);
            return await _startProcess;
        }

        // PORTED_RVA: 0x5ea9d88
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> Stop(
            EntityContext context,
            IServerWorkbenchCommandContext buildContext)
        {
            await WaitForCompletion();
            (bool hasWorkbench, IPrimitiveWorkbench serverWorkbench) = context.SyncModels.UserEntities.UserEntity.PrimitiveWorkbenchCollection
                .GetPrimitiveWorkbench(buildContext.WorkbenchGuid);
            if (hasWorkbench && serverWorkbench.IsStarted)
            {
                _stopProcess = Repeat(() => InnerStop(context, buildContext), RepeatTimes, StartRequestTimeGap);
                return await _stopProcess;
            }

            return new ValueTuple<IEither<IValue, IValue>, bool>(
                global::Models.Extensions.ValueExtensions.Consts.EmptyRight, false);
        }

        // PORTED_RVA: 0x5ea9e88
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> MoveProgressOnce(
            EntityContext context,
            IServerWorkbenchCommandContext buildContext)
        {
            await WaitForCompletion();
            _moveProcess = Repeat(() => InnerMoveProgressOnce(context, buildContext), RepeatTimes, StartRequestTimeGap);
            return await _moveProcess;
        }

        // PORTED_RVA: 0x5ea9f88
        private async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> InnerStart(
            EntityContext context,
            IServerWorkbenchCommandContext buildContext)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "grid", buildContext.GridId },
                { "guid", buildContext.WorkbenchGuid },
                { "workbench_type", buildContext.WorkbenchId },
                { "recipe", buildContext.RecipeId },
                { "fuel_resource", buildContext.FuelResourceId },
            };

            await Task.Yield();
            HybridActionContext actionContext = new HybridActionContext(
                ServerHybridActionsIds.StartWorkbench,
                global::Extensions.EmptyRaw.Default,
                args,
                string.Empty,
                string.Empty);
            var result = await context.Player.ServerCommandModel.AddAction(
                new InvokeServerHybridActionCommand(context.Player, actionContext));
            if (result.Item1.IsLeft)
            {
                return result;
            }

            return new ValueTuple<IEither<IValue, IValue>, bool>(
                new Right<IValue, IValue>(result.Item1.AsRight), false);
        }

        // PORTED_RVA: 0x5eaa074
        public IClientCommand GetSkipByAdsCommand(
            EntityContext context,
            IServerWorkbenchCommandContext buildContext)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "grid", buildContext.GridId },
                { "guid", buildContext.WorkbenchGuid },
            };
            HybridActionContext actionContext = new HybridActionContext(
                ServerHybridActionsIds.SkipAdsWorkbench,
                global::Extensions.EmptyRaw.Default,
                args,
                string.Empty,
                string.Empty);
            return new InvokeServerHybridActionCommand(context.Player, actionContext);
        }

        // PORTED_RVA: 0x5eaa324
        private async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> InnerStop(
            EntityContext context,
            IServerWorkbenchCommandContext buildContext)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "grid", buildContext.GridId },
                { "guid", buildContext.WorkbenchGuid },
            };

            await Task.Yield();
            HybridActionContext actionContext = new HybridActionContext(
                ServerHybridActionsIds.StopWorkbench,
                global::Extensions.EmptyRaw.Default,
                args,
                string.Empty,
                string.Empty);
            var result = await context.Player.ServerCommandModel.AddAction(
                new InvokeServerHybridActionCommand(context.Player, actionContext));
            if (result.Item1.IsLeft)
            {
                return result;
            }

            return new ValueTuple<IEither<IValue, IValue>, bool>(
                new Right<IValue, IValue>(result.Item1.AsRight), false);
        }

        // PORTED_RVA: 0x5eaa410
        private async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> InnerMoveProgressOnce(
            EntityContext context,
            IServerWorkbenchCommandContext buildContext)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "grid", buildContext.GridId },
                { "guid", buildContext.WorkbenchGuid },
                { "recipe", buildContext.RecipeId },
            };

            await Task.Yield();
            HybridActionContext actionContext = new HybridActionContext(
                ServerHybridActionsIds.WorkbenchMoveProgress,
                global::Extensions.EmptyRaw.Default,
                args,
                string.Empty,
                string.Empty);
            var result = await context.Player.ServerCommandModel.AddAction(
                new InvokeServerHybridActionCommand(context.Player, actionContext));
            if (result.Item1.IsLeft)
            {
                return result;
            }

            return new ValueTuple<IEither<IValue, IValue>, bool>(
                new Right<IValue, IValue>(result.Item1.AsRight), false);
        }

        // PORTED_RVA: 0x5eaa4fc
        private async IAwaiter<Unit> WaitForCompletion()
        {
            await _startProcess;
            await _stopProcess;
            await _moveProcess;
            return Unit.unit;
        }

        // PORTED_RVA: 0x5eaa5c4
        public IMessage GetSkipMessage(
            string gridId,
            string workbenchGuid,
            string resourceId,
            int skipAmount,
            string actionGuid)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "grid", gridId },
                { "guid", workbenchGuid },
                { "skip_amount", skipAmount },
            };
            return new ServerHybridActionMessage(ServerHybridActionsIds.SkipWorkbench, args, actionGuid);
        }

        // PORTED_RVA: 0x684c96c
        public async IAwaiter<bool> SyncRecipe<TWorkbench>(TWorkbench clientWorkbench)
            where TWorkbench : IWorkbench, IWorkbenchDataSynchronizer
        {
            EntityContext context = clientWorkbench.Context;
            var userEntity = context.SyncModels.UserEntities.UserEntity;
            (bool hasWorkbench, IPrimitiveWorkbench serverWorkbench) = userEntity.PrimitiveWorkbenchCollection.GetPrimitiveWorkbench(
                clientWorkbench.WorkbenchGuid);
            if (!hasWorkbench)
            {
                await clientWorkbench.StopWork(false);
                clientWorkbench.SynchronizeWorkingState(false);
                clientWorkbench.SynchronizeRecipeProgress(0.0, context.TsNow.Now);
                return false;
            }

            if (clientWorkbench.CurrentRecipeId != serverWorkbench.CurrentRecipe)
            {
                await clientWorkbench.StopWork(true);
                clientWorkbench.SynchronizeWorkingState(false);
                clientWorkbench.SynchronizeRecipeProgress(0.0, context.TsNow.Now);
                return false;
            }

            SyncWorkbenchProgress(clientWorkbench, context, serverWorkbench);
            if ((serverWorkbench.IsStarted ^ clientWorkbench.Working) && clientWorkbench.IsEnabled)
            {
                if (!serverWorkbench.IsStarted)
                {
                    clientWorkbench.SynchronizeWorkingState(false);
                    return false;
                }

                await clientWorkbench.Update(1.0);
                return false;
            }

            return true;
        }

        // PORTED_RVA: 0x5eaa73c
        public bool CheckFinishRecipe(EntityContext context, IServerWorkbenchCommandContext buildContext)
        {
            var userEntity = context.SyncModels.UserEntities.UserEntity;
            var building = userEntity.PrimitiveBuilderModel.GetBuilding(
                buildContext.GridId, buildContext.WorkbenchGuid);
            if (building.IsLeft)
            {
                return false;
            }

            (bool hasWorkbench, IPrimitiveWorkbench serverWorkbench) = userEntity.PrimitiveWorkbenchCollection.GetPrimitiveWorkbench(
                buildContext.WorkbenchGuid);
            if (!hasWorkbench)
            {
                return false;
            }

            if (!serverWorkbench.IsStarted)
            {
                return false;
            }

            if (!PrimitiveWorkbenchRecipe.Enum.TryFromId(
                serverWorkbench.CurrentRecipe, out IPrimitiveWorkbenchRecipe recipe))
            {
                return false;
            }

            return recipe.RecipePrice.Check(new global::Models.Rewards.EntityContext(userEntity));
        }

        // PORTED_RVA: 0x684cc3c
        private static void SyncWorkbenchProgress<TWorkbench>(
            TWorkbench clientWorkbench,
            EntityContext context,
            IPrimitiveWorkbench serverWorkbench)
            where TWorkbench : IWorkbench, IWorkbenchDataSynchronizer
        {
            double now = context.TsNow.Now;
            double serverElapsed = now - (serverWorkbench.StartTs / 1000L);
            if (clientWorkbench.Progress > serverElapsed)
            {
                clientWorkbench.SynchronizeRecipeProgress(Math.Max(0.0, serverElapsed - ServerTimeAberration), now);
            }
        }

        // PORTED_RVA: 0x5eaadf0
        private async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> Repeat(
            Func<IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>>> method,
            int times,
            int milisecondsGap)
        {
            while (true)
            {
                ValueTuple<IEither<IValue, IValue>, bool> result = await method();
                if (result.Item1.IsRight)
                {
                    return result;
                }

                result.Item1.AsLeft.AsString(string.Empty);
                if (!result.Item2)
                {
                    return result;
                }

                await Task.Delay(milisecondsGap);
                milisecondsGap <<= 1;
                int prevTimes = times;
                times--;
                if (prevTimes < 1)
                {
                    return result;
                }
            }
        }
    }
}
