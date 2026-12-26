// PORTED_CLASS: Assets.Core.Models.Location.CharactersCullingDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class CharactersCullingDescription : global::Assets.Core.Models.Description.Description
    {
        public enum Mode
        {
            Full = 0,
            OnlyVisual = 1,
            None = 2,
        }

        // PORTED_RVA: 0x5cee268
        public float Radius { get; }

        // PORTED_RVA: 0x5cee270
        public float CorpseRadius { get; }

        // PORTED_RVA: 0x5cee278
        public int RestoreRatePercentPerFrame { get; }

        // PORTED_RVA: 0x5cee280
        public int CullRatePercentPerFrame { get; }

        // PORTED_RVA: 0x5cee288
        public Mode DepthMode { get; private set; }

        // PORTED_RVA: 0x5cee298
        public IList<CharactersCullingFilterDescription> Filters { get; }

        // PORTED_RVA: 0x5cee2a0
        public CharactersCullingDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Radius = descrNode.GetFloat("radius", 15f);
            CorpseRadius = descrNode.GetFloat("corpse_radius", 30f);
            RestoreRatePercentPerFrame = descrNode.GetInt("restore_rate_percent_per_frame", 20);
            CullRatePercentPerFrame = descrNode.GetInt("cull_rate_percent_per_frame", 10);
            DepthMode = descrNode.GetEnum<Mode>("depth_mode", null).AssertIsTrue("Parameter 'depth_mode' must be specified");
            Filters = CreateDescriptionList(descrNode.GetNodeList("filters"), node => new CharactersCullingFilterDescription(node));
        }

        // PORTED_RVA: 0x5cee53c
        public CharactersCullingScheduler CreateResolver(GameManager manager, BattleController battleController, LocationCharactersController locationCharactersController)
        {
            return new CharactersCullingScheduler(manager, battleController, locationCharactersController, this);
        }
    }
}
