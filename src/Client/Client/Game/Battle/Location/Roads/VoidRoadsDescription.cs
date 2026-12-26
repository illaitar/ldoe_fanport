// PORTED_CLASS: Client.Game.Battle.Location.Roads.VoidRoadsDescription
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Location;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads
{
    public class VoidRoadsDescription : RoadsDescriptionBase
    {
        // PORTED_RVA: 0x5258040
        // PORTED_RVA: 0x5258198
        public static IRoadsDescription Instance { get; } = new VoidRoadsDescription();

        // PORTED_RVA: 0x5258098
        private VoidRoadsDescription()
            : base(string.Empty, Consts.EmptyNode)
        {
        }

        // PORTED_RVA: 0x5258110
        public override IRoadsController CreateRoadsController(GameManager manager, LocationDescription description, Camera camera, Transform locationTransform)
        {
            return VoidRoadsController.Instance;
        }
    }
}
