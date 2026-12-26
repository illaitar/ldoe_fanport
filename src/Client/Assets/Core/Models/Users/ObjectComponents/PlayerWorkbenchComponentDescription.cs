// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.PlayerWorkbenchComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class PlayerWorkbenchComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb5ec4
        public string PlayerWorkbenchId { get; }

        // PORTED_RVA: 0x5fb5ecc
        public PlayerWorkbenchComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PlayerWorkbenchId = descrNode.GetString("player_workbench_id", string.Empty);
        }

        // PORTED_RVA: 0x5fb5f84
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb5f88
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
