// PORTED_CLASS: Assets.Core.Game.Battle.Character.SupportNpcBodyPartController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class SupportNpcBodyPartController : global::Assets.Core.Game.Battle.Character.BodyPartControllerBase
    {
        private readonly global::System.Collections.Generic.IList<string> _bodyPartsToUpdate = new global::System.Collections.Generic.List<string>
        {
            global::Assets.Core.Models.Characters.Views.BodyPartTypes.HEAD,
            global::Assets.Core.Models.Characters.Views.BodyPartTypes.CHEST,
            global::Assets.Core.Models.Characters.Views.BodyPartTypes.LEGS,
            global::Assets.Core.Models.Characters.Views.BodyPartTypes.BOOTS
        };

        // PORTED_RVA: 0x4bc9848
        public SupportNpcBodyPartController(global::Assets.Core.Models.Characters.Views.CharacterModelView modelView)
            : base(modelView)
        {
        }

        // PORTED_RVA: 0x4bc9aa0
        public override void Init()
        {
            _parts["weapon"] = "0";
            _parts["chest"] = "1";
            _parts["legs"] = "2";
            _parts["head"] = "3";
            _parts["boots"] = "4";
            UpdateBodyParts();
        }

        // PORTED_RVA: 0x4bc9c30
        public override void UpdateBodyParts()
        {
            foreach (string bodyPartType in _bodyPartsToUpdate)
            {
                UpdateBodyPart(bodyPartType);
            }
        }

        // PORTED_RVA: 0x4bc9ed4
        public override global::System.Collections.Generic.IEnumerable<string> GetBodyPartsNeedsToUpdate()
        {
            return _bodyPartsToUpdate;
        }
    }
}
