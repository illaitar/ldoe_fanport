// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.Movements.WalkMovementController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Models.Content;
using Extensions;
using Utils;

namespace Assets.Core.Game.Dialogs.GoToLocation.States.Movements
{
    public sealed class WalkMovementController : MovementControllerBase
    {
        private const string MovementType = "walk";

        // PORTED_RVA: 0x501afac
        protected override void OnInit()
        {
            double speed = Movement.GlobalMapDescription.MinSpeed.Generate(Manager.Player);
            int timeSec = (int)(Distance / speed);
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToPlan != null)
            {
                var plan = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToPlan;
                timeSec = (int)System.Math.Ceiling(plan.WalkRealTimeSec);
                _timeLabel.text = timeSec > 0 ? TextHelper.ParsTime(timeSec) : string.Empty;
                SetMovementActive(plan.Reachable);
                return;
            }
            _timeLabel.text = timeSec > 0 ? TextHelper.ParsTime(timeSec) : string.Empty;
            bool isFreeRun = LocationDescription.UseFreeRunRequirement.Check(Manager.Player);
            SetMovementActive(!isFreeRun && IsMovementAvailable());
        }

        // PORTED_RVA: 0x501b20c
        protected override void OnSecondsRateTick()
        {
            UpdateMoveButtonInteractable(true);
        }

        // PORTED_RVA: 0x501b214
        protected override async void OnMoveClick()
        {
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToCell.HasValue)
            {
                var ow = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance;
                var target = ow.PendingGoToCell.Value;
                if (ow.StartMapTravel(target, global::Client.Core.OpenWorld.OpenWorldTravelMode.Walk, out _))
                {
                    CallMovementStarted();
                }
                return;
            }
            if (!await IsMovementAllowedAsync())
            {
                return;
            }
            CrashlyticsManager.GlobalMapMovement(
                Movement.GlobalMapLocationDescription.Id,
                LocationDescription.Id,
                MovementType);
            Movement.MoveToPoint(LocationDescription);
            Manager.AnalyticsManager.HeroChangeLocation(LocationDescription.Id, 0, MovementType);
            if (!Manager.NotificationsManager.Enabled)
            {
                ContentView contentView = Manager.References.ContentViews["allow_notifications_dialog"];
                string category = contentView.ParamsNode.GetString("notification_category", string.Empty);
                if (LdoePlayerPrefs.GetInt(category, 0) == 0)
                {
                    YesNoDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
                    string caption = contentView.ParamsNode.GetString("caption", string.Empty);
                    string description = contentView.ParamsNode.GetString("description", string.Empty);
                    string confirm = contentView.ParamsNode.GetString("confirm", string.Empty);
                    dialog.Setup(caption, description, confirm, true);
                    dialog.AddOnConfirm(OnNotificationDialogConfirm);
                    dialog.Show();
                    LdoePlayerPrefs.SetInt(category, 1);
                    LdoePlayerPrefs.Save();
                }
            }
            CallMovementStarted();
        }

        // PORTED_RVA: 0x501b2bc
        protected override bool IsMovementAvailable()
        {
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToPlan != null)
            {
                return global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToPlan.Reachable;
            }
            return LocationDescription.WalkRequirement.Check(Manager.Player);
        }

        // PORTED_RVA: 0x501b380
        private void OnNotificationDialogConfirm(bool result)
        {
            if (result)
            {
                Manager.NotificationsManager.SetEnable(true);
            }
        }

        // PORTED_RVA: 0x501b44c
        public WalkMovementController()
        {
        }
    }
}
