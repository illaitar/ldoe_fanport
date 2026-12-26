// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.BunkerSceneObjectController
using System;

namespace Assets.Core.Game.Battle.Location.Bunker
{
    [Serializable]
    public class BunkerSceneObjectController
    {
        public string Id;
        public ControllerBase Controller;
        public int CoordsKey;
        public string RequirementId;
        public string PlayerRequirementId;
        public bool Morph;

        // PORTED_RVA: 0x4b84c20
        public BunkerSceneObjectController()
        {
        }
    }
}
