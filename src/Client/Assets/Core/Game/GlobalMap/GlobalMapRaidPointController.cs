// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapRaidPointController
using Assets.Core.Game.GlobalMap.GlobalMapPoint;
using Assets.Core.Game.GlobalMap.MapUI.Pointers;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.GlobalMap
{
    public class GlobalMapRaidPointController : CommingToHomeEventPointController
    {
        // PORTED_RVA: 0x483c274
        public GlobalMapRaidPointController(GameManager manager, GlobalMapUiController globalMapUiController, Player player, GlobalMapPlayerModelView playerModelView, GlobalMapLocationDescription locationDescription, GlobalMapHordePointContainer container)
            : base(manager, globalMapUiController, player, playerModelView, locationDescription, container)
        {
        }

        // PORTED_RVA: 0x483c27c
        protected override MapFollowPointer GetPointer()
        {
            return _globalMapUiController.Container.MapPointersController.Container.RaidersPointer;
        }
    }
}
