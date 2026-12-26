// PORTED_CLASS: Assets.Core.Game.Battle.Character.BotBodyPartController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class BotBodyPartController : global::Assets.Core.Game.Battle.Character.BodyPartControllerBase
    {
        private readonly global::System.Collections.Generic.IList<string> _bodyPartsToUpdate = new global::System.Collections.Generic.List<string>
        {
            global::Assets.Core.Models.Characters.Views.BodyPartTypes.HEAD,
            global::Assets.Core.Models.Characters.Views.BodyPartTypes.CHEST,
            global::Assets.Core.Models.Characters.Views.BodyPartTypes.LEGS,
            global::Assets.Core.Models.Characters.Views.BodyPartTypes.BOOTS,
            global::Assets.Core.Models.Characters.Views.BodyPartTypes.BACKPACK,
            global::Assets.Core.Models.Characters.Views.BodyPartTypes.QUICK
        };

        // PORTED_RVA: 0x4b934ec
        public BotBodyPartController(global::Assets.Core.Models.Characters.Views.CharacterModelView modelView)
            : base(modelView)
        {
        }

        // PORTED_RVA: 0x4b93800
        public override void Init()
        {
            _parts["weapon"] = "0";
            _parts["backpack"] = "1";
            _parts["boots"] = "2";
            _parts["head"] = "3";
            _parts["chest"] = "4";
            _parts["legs"] = "5";
            _parts["quick"] = "6";
            UpdateBodyParts();
        }

        // PORTED_RVA: 0x4b93a10
        public override void UpdateBodyParts()
        {
            foreach (string bodyPartType in _bodyPartsToUpdate)
            {
                UpdateBodyPart(bodyPartType);
            }
        }

        // PORTED_RVA: 0x4b93cb0
        public override global::System.Collections.Generic.IEnumerable<string> GetBodyPartsNeedsToUpdate()
        {
            return _bodyPartsToUpdate;
        }
    }
}
