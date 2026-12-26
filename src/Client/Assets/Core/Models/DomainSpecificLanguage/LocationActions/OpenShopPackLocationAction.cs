// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OpenShopPackLocationAction
using Assets.Core.Game.Shop;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class OpenShopPackLocationAction : LocationActionBase<OpenShopPackLocationActionDescription>
    {
        private readonly BattleContext _context;
        private double _timeLeft;

        // PORTED_RVA: 0x45820f0
        public OpenShopPackLocationAction(OpenShopPackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
        }

        // PORTED_RVA: 0x4582178
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x458217c
        protected override void OnStart()
        {
            _timeLeft = Description.Delay;
        }

        // PORTED_RVA: 0x45821c8
        public override void Update(double deltaTime)
        {
            _timeLeft -= deltaTime;
            if (_timeLeft > 0.0)
            {
                return;
            }

            ShopDialogController dialog = _context.ManagerModelView.DialogsModel.PreinitializedDialogsModelView.GetDialog<ShopDialogController>("shop");
            dialog?.OpenShopPackDialog(Description.PackId);
            Complete();
        }

        // PORTED_RVA: 0x45822e0
        protected override void Disposed()
        {
        }
    }
}
