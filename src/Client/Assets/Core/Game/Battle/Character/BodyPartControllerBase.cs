// PORTED_CLASS: Assets.Core.Game.Battle.Character.BodyPartControllerBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public abstract class BodyPartControllerBase : global::Assets.Core.Game.Battle.Character.IBodyPartController
    {
        protected readonly global::System.Collections.Generic.Dictionary<string, string> _parts = new global::System.Collections.Generic.Dictionary<string, string>();
        protected readonly global::System.Collections.Generic.Dictionary<string, int> _bodyPartId = new global::Assets.Core.Models.Description.Descriptions<int>();
        protected readonly global::Assets.Core.Models.Characters.Views.CharacterModelView _modelView;

        // PORTED_RVA: 0x4b93120
        protected BodyPartControllerBase(global::Assets.Core.Models.Characters.Views.CharacterModelView modelView)
        {
            _modelView = modelView;
        }

        public abstract void Init();
        public abstract void UpdateBodyParts();
        public abstract global::System.Collections.Generic.IEnumerable<string> GetBodyPartsNeedsToUpdate();

        // PORTED_RVA: 0x4b93210
        public string GetPart(string itemTag)
        {
            return _parts[itemTag];
        }

        // PORTED_RVA: 0x4b93268
        public int GetBodyPartIndex(string itemTag)
        {
            return _bodyPartId[itemTag];
        }

        // PORTED_RVA: 0x4b932c0
        public void UpdateBodyPart(string bodyPartType)
        {
            _bodyPartId[bodyPartType] = _modelView.SkinsView.GetBodyPartId(bodyPartType, true);
        }

        // PORTED_RVA: 0x4b93308
        public void SetPartId(string bodyPartType, int partId)
        {
            _bodyPartId[bodyPartType] = partId;
        }
    }
}
