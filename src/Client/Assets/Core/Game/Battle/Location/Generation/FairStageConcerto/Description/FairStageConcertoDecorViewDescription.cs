// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoDecorViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description
{
    public class FairStageConcertoDecorViewDescription : global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView
    {
        // PORTED_RVA: 0x4b6fcbc
        public global::System.Collections.Generic.IList<global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoPlayerDescription> Players { get; }

        // PORTED_RVA: 0x4b6fcc4
        public bool AnimateCamera { get; }

        // PORTED_RVA: 0x4b6fccc
        public FairStageConcertoDecorViewDescription(string id, global::System.Collections.Generic.IDictionary<string, object> node) : base(id, node)
        {
            AnimateCamera = node.GetBool("animate_camera");
            Players = new List<FairStageConcertoPlayerDescription>();
            foreach (IDictionary<string, object> playerNode in node.GetNodeList("players"))
            {
                Players.Add(new FairStageConcertoPlayerDescription(playerNode));
            }
        }
    }
}
