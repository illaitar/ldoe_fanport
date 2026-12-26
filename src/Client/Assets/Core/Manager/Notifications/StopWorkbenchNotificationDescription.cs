// PORTED_CLASS: Assets.Core.Manager.Notifications.StopWorkbenchNotificationDescription
namespace Assets.Core.Manager.Notifications
{
    public class StopWorkbenchNotificationDescription : global::Assets.Core.Manager.Notifications.NotificationDescription
    {
        private const string Category = "workbench_finish";

        // PORTED_RVA: 0x582d398
        public StopWorkbenchNotificationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x582d408
        public override bool Check(global::Assets.Core.Manager.GameManager gameManager)
        {
            global::Assets.Core.Models.Users.LocationModel home = gameManager.LocationsManager.GetLocation("home", 0);
            if (home == null)
            {
                return false;
            }

            if (!home.BuilderModel.Furnitures.TypedBuildings.TryGetValue(Id, out global::System.Collections.Generic.IList<global::Assets.Core.Models.Builder.Building.IFurnitureBuilding> buildings))
            {
                return false;
            }

            foreach (global::Assets.Core.Models.Builder.Building.IFurnitureBuilding building in buildings)
            {
                global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench = building.Get<global::Assets.Core.Models.Builder.Workbench.IWorkbench>("workbench");
                global::Assets.Core.Models.Builder.Workbench.StopWorkbenchState status = workbench.GetStatusStop();
                if (status != global::Assets.Core.Models.Builder.Workbench.StopWorkbenchState.Stopped
                    && status != global::Assets.Core.Models.Builder.Workbench.StopWorkbenchState.FuelEmpty
                    && GetDelayFromWorkbench(gameManager, workbench).Seconds >= 2)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x582db24
        public override long GetDelay(global::Assets.Core.Manager.GameManager gameManager)
        {
            double minStopTs = double.MaxValue;
            global::Assets.Core.Models.Users.LocationModel home = gameManager.LocationsManager.GetLocation("home", 0);
            foreach (global::Assets.Core.Models.Builder.Building.IFurnitureBuilding building in home.BuilderModel.Furnitures.TypedBuildings[Id])
            {
                double stopTs = building.Get<global::Assets.Core.Models.Builder.Workbench.IWorkbench>("workbench").GetStopTs();
                if (stopTs > 0d && stopTs < minStopTs)
                {
                    minStopTs = stopTs;
                }
            }

            return (long)global::System.TimeSpan.FromSeconds(minStopTs - gameManager.Player.TimeNow).TotalMilliseconds;
        }

        // PORTED_RVA: 0x582e144
        public override global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> BuildNotifications(global::Assets.Core.Manager.GameManager gameManager)
        {
            global::Assets.Core.Manager.Notifications.Notification[] notifications = new global::Assets.Core.Manager.Notifications.Notification[]
            {
                new global::Assets.Core.Manager.Notifications.Notification(Category, Id, Title, Text, GetDelay(gameManager), "workbench.complete", "android_ntf_channels_workbench_finish_category", Description)
            };
            return new global::Framework.Legacy.Core.Either.Right<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>>(notifications);
        }

        // PORTED_RVA: 0x582da24
        private global::System.TimeSpan GetDelayFromWorkbench(global::Assets.Core.Manager.GameManager gameManager, global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            return global::System.TimeSpan.FromSeconds(workbench.GetStopTs() - gameManager.Player.TimeNow);
        }
    }
}
