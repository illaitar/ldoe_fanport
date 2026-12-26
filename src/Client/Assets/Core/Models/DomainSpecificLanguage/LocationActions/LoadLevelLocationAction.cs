// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.LoadLevelLocationAction
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class LoadLevelLocationAction : LocationActionBase<LoadLevelLocationActionDescription>
    {
        private readonly BattleContext _context;

        // PORTED_RVA: 0x456e7f8
        public LoadLevelLocationAction(LoadLevelLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
        }

        // PORTED_RVA: 0x456e880
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x456e884
        protected override void OnStart()
        {
            GlobalMapMovement globalMapMovement = _context.Player.GlobalMapMovement;
            GlobalMapLocationDescription description = string.IsNullOrEmpty(Description.GlobalLocation)
                ? globalMapMovement.GlobalMapLocationDescription
                : globalMapMovement.GlobalMapDescription.Locations[Description.GlobalLocation];
            _context.LocationModel.StopOnLeave();
            globalMapMovement.SetLocation(description, Description.Level, string.Empty);
            Complete();
        }

        // PORTED_RVA: 0x456e9a4
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x456e9a8
        protected override void Disposed()
        {
        }
    }
}
