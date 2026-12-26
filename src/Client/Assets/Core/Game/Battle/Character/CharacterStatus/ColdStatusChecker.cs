// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterStatus.ColdStatusChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.CharacterStatus
{
    public class ColdStatusChecker : global::Assets.Core.Game.Battle.Character.CharacterStatus.CharacterStatusCheckerBase<global::Assets.Core.Models.Resources.LimitedResource>
    {
        // PORTED_RVA: 0x4bdef24
        public ColdStatusChecker(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Models.Resources.LimitedResource resource)
            : base(manager, characterController, resource)
        {
        }

        // PORTED_RVA: 0x4bdef94
        public override void Init()
        {
            base.Init();
            CharacterController.CharacterContainer.AnimatorController.SetColdMode(ChangeTrigger);
        }

        // PORTED_RVA: 0x4bdf010
        protected override bool CheсkTrigger()
        {
            double threshold = CharacterController.Model.AvatarDescription.StatDamage.TryGetValue(Resource.Id, out global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount amount)
                ? amount.Generate(Manager.Player, Manager.Player.Context.Arguments)
                : Resource.Maximum;
            return Resource.GetAmount() >= threshold;
        }

        // PORTED_RVA: 0x4bdf208
        protected override void OnTriggerChange(bool changeTrigger)
        {
            if (changeTrigger)
            {
                global::Assets.Core.Models.Users.LocationObject.BattleContext context = new global::Assets.Core.Models.Users.LocationObject.BattleContext(
                    Manager.Player,
                    Manager.SyncContext,
                    Manager.LocationsManager.Current,
                    Manager.References,
                    Manager.AnalyticsManager,
                    Manager.TsNow,
                    Manager.ModelView,
                    Manager.Engine,
                    Manager.SyncGameManager.UserNow,
                    Manager.LocationsManager);
                global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LocationActionDescriptionBase description = context.References.LocationActions.Get<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LocationActionDescriptionBase>("cancel_character_action");
                global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction action = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction>(
                    description.Type,
                    description,
                    context,
                    CharacterController.Model,
                    null);
                Manager.LocationsManager.Current.Actions.AddAction(action);
            }

            CharacterController.CharacterContainer.AnimatorController.SetColdMode(changeTrigger);
        }
    }
}
