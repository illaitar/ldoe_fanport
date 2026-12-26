// PORTED_CLASS: Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneViewDescription
namespace Assets.Core.Game.Battle.Gui.WheelOfFortune
{
    public sealed class VipWheelOfFortuneViewDescription : global::Assets.Core.Game.Battle.Gui.WheelOfFortune.WheelOfFortuneViewDescription
    {
        // PORTED_RVA: 0x4c84580
        public global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipSectorViewDescription> SectorsViewDescriptions { get; }

        // PORTED_RVA: 0x4c84588
        public string WheelsCoinsResourceId { get; }

        // PORTED_RVA: 0x4c84590
        public global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneServerVariantsDescription ServerVariants { get; }

        // PORTED_RVA: 0x4c84598
        public int LastLevelVipPoints { get; }

        // PORTED_RVA: 0x4c845a0
        public int SuperVipSpinCost { get; }

        // PORTED_RVA: 0x4c845a8
        public string VipExperienceResourceId { get; }

        // PORTED_RVA: 0x4c845b0
        public VipWheelOfFortuneViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            SectorsViewDescriptions = CreateSectorsViewDescriptions(global::Extensions.RawNodeExtension.GetNode(descrNode, "sectors"));
            WheelsCoinsResourceId = global::Extensions.RawNodeExtension.GetString(descrNode, "wheels_coins_resource_id", "");
            ServerVariants = new global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneServerVariantsDescription(global::Extensions.RawNodeExtension.TryGetNode(descrNode, "server_variants"));
            LastLevelVipPoints = global::Extensions.RawNodeExtension.GetInt(descrNode, "last_level_vip_points", 0);
            SuperVipSpinCost = global::Extensions.RawNodeExtension.GetInt(descrNode, "super_vip_spin_cost", 0);
            VipExperienceResourceId = global::Extensions.RawNodeExtension.GetString(descrNode, "vip_experience_resource_id", "");
        }

        // PORTED_RVA: 0x4c84780
        private static global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipSectorViewDescription> CreateSectorsViewDescriptions(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipSectorViewDescription> result =
                new global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipSectorViewDescription>();
            foreach (string key in node.Keys)
            {
                result[int.Parse(key)] = new global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipSectorViewDescription(key, global::Extensions.RawNodeExtension.GetNode(node, key));
            }
            return result;
        }
    }
}
