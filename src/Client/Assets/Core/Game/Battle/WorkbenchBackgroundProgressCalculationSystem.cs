// PORTED_CLASS: Assets.Core.Game.Battle.WorkbenchBackgroundProgressCalculationSystem
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Extensions;
using Models.Unit;

namespace Assets.Core.Game.Battle
{
    public class WorkbenchBackgroundProgressCalculationSystem
    {
        private readonly LocationModel _locationModel;

        // PORTED_RVA: 0x4a4a048
        public WorkbenchBackgroundProgressCalculationSystem(LocationModel locationModel)
        {
            _locationModel = locationModel;
        }

        // PORTED_RVA: 0x4a4a078
        public async IAwaiter<Unit> Calculate()
        {
            double now = _locationModel.Context.TsNow.Now;
            IWorkbench[] workingWorkbenches = GetWorkingWorkbenches(_locationModel).ToArray();
            await WorkbenchesStateValidation(workingWorkbenches);
            HashSet<IWorkbench> toUpdate = new HashSet<IWorkbench>(WorkbenchesNeededToUpdate(workingWorkbenches, now));
            while (toUpdate.Any(workbench => workbench.Working && workbench.LastUpdateTs < now))
            {
                (double minTime, IWorkbench workbenchToStop) = GetMinTimeToStopSomeWorkbench(toUpdate, now);
                if (workbenchToStop == null)
                {
                    return Unit.unit;
                }

                await UpdateWorkbenches(toUpdate, now, minTime + 1e-05, workbenchToStop);
                toUpdate.Remove(workbenchToStop);
                MarkUpdateRecipe(toUpdate);
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x4a4a144
        private async IAwaiter<bool> WorkbenchesStateValidation(ICollection<IWorkbench> workbenches)
        {
            foreach (IWorkbench workbench in workbenches)
            {
                if (workbench.Working && workbench.Recipe == null)
                {
                    await workbench.StopWork(false);
                }
            }

            return true;
        }

        // PORTED_RVA: 0x4a4a210
        private async IAwaiter<Unit> UpdateWorkbenches(IEnumerable<IWorkbench> workbenches, double now, double deltaTime, IWorkbench lastUpdatingWorkbench = null)
        {
            List<IAwaiter<bool>> tasks = new List<IAwaiter<bool>>();
            foreach (IWorkbench workbench in workbenches)
            {
                if (workbench == lastUpdatingWorkbench || !workbench.Working)
                {
                    continue;
                }

                tasks.Add(workbench.Update(MathHelper.Clamp(deltaTime, 0.0, now - workbench.LastUpdateTs)));
            }

            await tasks.WhenAll();
            if (lastUpdatingWorkbench != null)
            {
                await lastUpdatingWorkbench.Update(MathHelper.Clamp(deltaTime, 0.0, now - lastUpdatingWorkbench.LastUpdateTs));
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x4a4a310
        private void MarkUpdateRecipe(IEnumerable<IWorkbench> workbenches)
        {
            foreach (IWorkbench workbench in workbenches)
            {
                workbench.UpdateRecipe();
            }
        }

        // PORTED_RVA: 0x4a4a61c
        private IEnumerable<IWorkbench> WorkbenchesNeededToUpdate(IEnumerable<IWorkbench> workbenches, double now)
        {
            return workbenches.Where(workbench => workbench.Working && workbench.LastUpdateTs < now);
        }

        // PORTED_RVA: 0x4a4a6fc
        private (double, IWorkbench) GetMinTimeToStopSomeWorkbench(IEnumerable<IWorkbench> workbenches, double now)
        {
            double minTime = double.MaxValue;
            IWorkbench minWorkbench = null;
            foreach (IWorkbench workbench in workbenches)
            {
                double diff = Math.Min(workbench.GetStopTs(), now) - workbench.LastUpdateTs;
                if (diff > 0.0 && diff < minTime)
                {
                    minTime = diff;
                    minWorkbench = workbench;
                }
            }

            return (minTime, minWorkbench);
        }

        // PORTED_RVA: 0x4a4ab3c
        private IEnumerable<IWorkbench> GetWorkingWorkbenches(LocationModel location)
        {
            foreach (IFurnitureBuilding furniture in location.BuilderModel.Furnitures.Values)
            {
                IWorkbench workbench = furniture.TryGet<IWorkbench>("workbench");
                if (workbench != null && workbench.Working)
                {
                    yield return workbench;
                }
            }
        }
    }
}
