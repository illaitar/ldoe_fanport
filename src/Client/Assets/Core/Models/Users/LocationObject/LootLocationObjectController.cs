// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LootLocationObjectController
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject.View;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LootLocationObjectController : ILocationObjectController, ILocationObjectViewController
    {
        private readonly LootObjectModel _lootObjectModel;
        private readonly BattleContext _context;
        private readonly IViewContext _viewContext;

        // PORTED_RVA: 0x607c680
        public LocationChestController LocationChestController { get; }

        // PORTED_RVA: 0x607c688
        public ILocationObjectContainer Container => LocationChestController.Container;

        // PORTED_RVA: 0x607c6a0
        public LootLocationObjectController(
            LocationChestController locationChestController,
            LootObjectModel lootObjectModel,
            BattleContext context,
            IViewContext viewContext)
        {
            _context = context;
            _viewContext = viewContext;
            _lootObjectModel = lootObjectModel;
            LocationChestController = locationChestController;
        }

        // PORTED_RVA: 0x607c714
        public void Init()
        {
            LocationChestController.Init(null, _lootObjectModel, _context, _viewContext);
            Vector3 position = _lootObjectModel.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 rotation = _lootObjectModel.GetProperty<IPrimitiveProperty<Vector3>>("rotation").Value;
            LocationChestController.SetPosition(position, Quaternion.Euler(rotation), Vector3.one);
            LocationChestController.InitMiniMapIcon();
        }

        // PORTED_RVA: 0x607c9a0
        public bool ResourceCheckerContainsPoint(Vector3 point)
        {
            for (int i = 0; i < LocationChestController.Container.ObjectResourceCheckers.Length; i++)
            {
                if (LocationChestController.Container.ObjectResourceCheckers[i].bounds.Contains(point))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x607cb68
        public void Dispose()
        {
            LocationChestController.Dispose();
        }
    }
}
