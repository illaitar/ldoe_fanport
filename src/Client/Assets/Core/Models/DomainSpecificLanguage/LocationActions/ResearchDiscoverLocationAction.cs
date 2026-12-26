// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ResearchDiscoverLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ResearchDiscoverLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private BattleContext _battleContext;
        private ILocationObject _owner;
        private ILocationObject _target;

        // PORTED_RVA: 0x45965ac
        public ResearchDiscoverLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _battleContext = context;
            _owner = owner;
            _target = target;
        }

        // PORTED_RVA: 0x4596654
        protected override void OnInit()
        {
            string researchId = _target.GetProperty<IPrimitiveProperty<string>>("research_id").Value;
            _battleContext.ManagerModelView.DecorativeNotifyQueue.Enqueue("reward_notify", () =>
            {
                RewardNotifyDialogContoller dialog = _battleContext.ManagerModelView.DialogsModel.OverlayDialogs.Get<RewardNotifyDialogContoller>("reward_notify");
                dialog.SetResearchId(researchId);
                dialog.Show();
            });
            _battleContext.Player.Researches[researchId].Discover(_battleContext.Player);
            _battleContext.AnalyticsManager.LocationTrigger(_battleContext.LocationModel.Id, "acid_bath_discover");
        }

        // PORTED_RVA: 0x4596968
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x45969b0
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45969b4
        protected override void Disposed()
        {
        }
    }
}
