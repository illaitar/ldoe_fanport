// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.View.LocationObjectViewDescription
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users.LocationObjectChecker;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObject.View
{
    public class LocationObjectViewDescription : Description.Description
    {
        protected readonly string _useIcon;
        private readonly Dictionary<string, string> _useIconsSwitch;

        // PORTED_RVA: 0x6083f08
        public Dictionary<string, string> AdditionalComponents { get; }

        // PORTED_RVA: 0x6083f10
        public string CustomMinimapIcon { get; }

        // PORTED_RVA: 0x6083f18
        public float MinimapIconScale { get; }

        // PORTED_RVA: 0x6083f20
        public float UseRadius { get; }

        // PORTED_RVA: 0x6083f28
        public Vector3 UsePointPosition { get; }

        // PORTED_RVA: 0x6083f34
        public Vector3 MinimapIconPosition { get; }

        // PORTED_RVA: 0x6083f40
        public UseTargetSelectionStyle UseStyle { get; }

        // PORTED_RVA: 0x6083f48
        public bool UseDefaultGatheringSfx { get; }

        // PORTED_RVA: 0x6083f50
        public string OverwriteGatheringSfxId { get; }

        // PORTED_RVA: 0x6083f58
        public string Name { get; }

        // PORTED_RVA: 0x6083048
        public LocationObjectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _useIcon = descrNode.GetString("use_icon", "UI/Icon_Interact");

            IDictionary<string, object> useIconsSwitch = descrNode.TryGetNode("use_icons_switch");
            if (useIconsSwitch.Count > 0)
            {
                _useIconsSwitch = new Dictionary<string, string>();
                foreach (KeyValuePair<string, object> pair in useIconsSwitch)
                {
                    _useIconsSwitch.Add(pair.Key, pair.Value.ToString());
                }
            }

            if (descrNode.ContainsKey("additional_components"))
            {
                AdditionalComponents = new Dictionary<string, string>();
                foreach (KeyValuePair<string, object> pair in descrNode.TryGetNode("additional_components"))
                {
                    AdditionalComponents.Add(pair.Key, pair.Value.ToString());
                }
            }

            CustomMinimapIcon = descrNode.GetString("custom_minimap_icon", "");
            MinimapIconScale = descrNode.GetFloat("minimap_icon_scale", 0f);
            UseRadius = descrNode.GetFloat("use_radius", 0f);
            UsePointPosition = descrNode.GetVector3("use_point_position", default);
            MinimapIconPosition = descrNode.GetVector3("minimap_icon_position", default);
            UseDefaultGatheringSfx = descrNode.GetBool("use_default_gathering_sfx", true);
            OverwriteGatheringSfxId = descrNode.GetString("overwrite_gathering_sfx_id", "");
            UseStyle = descrNode.GetEnum<UseTargetSelectionStyle>("use_style", UseTargetSelectionStyle.DefaultCircle).GetValueOrDefault();
            Name = descrNode.GetString("name", "");
        }

        // PORTED_RVA: 0x6083f60
        [Conditional("UNITY_EDITOR")]
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x6083f64
        public virtual string GetUseIcon(BattleContext context, ILocationObject locationObject)
        {
            if (_useIconsSwitch != null)
            {
                Descriptions<ILocationObjectChecker> checkers = context.References.LocationObjectCheckers;
                foreach (KeyValuePair<string, string> pair in _useIconsSwitch)
                {
                    if (checkers[pair.Key].Check(context, context.Player.Character, locationObject, EmptyReasoner.Default))
                    {
                        return pair.Value;
                    }
                }
            }

            return _useIcon;
        }
    }
}
