// PORTED_CLASS: Assets.Core.Game.Battle.Gui.WheelOfFortune.WheelOfFortuneViewDescription
namespace Assets.Core.Game.Battle.Gui.WheelOfFortune
{
    public abstract class WheelOfFortuneViewDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4c8625c
        public string RandomId { get; }

        // PORTED_RVA: 0x4c86264
        public string GlobalTimerId { get; }

        // PORTED_RVA: 0x4c8626c
        public global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineVariantsDescription VariantsDescription { get; }

        // PORTED_RVA: 0x4c86274
        public global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward> FinishSpinRewards { get; }

        // PORTED_RVA: 0x4c82f44
        protected WheelOfFortuneViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            RandomId = global::Extensions.RawNodeExtension.GetString(descrNode, "random_id", "");
            GlobalTimerId = global::Extensions.RawNodeExtension.GetString(descrNode, "global_timer_id", "");
            VariantsDescription = new global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineVariantsDescription(global::Extensions.RawNodeExtension.GetNode(descrNode, "variants"));
            FinishSpinRewards = CreateFinishSpinRewards(global::Extensions.RawNodeExtension.GetNode(descrNode, "finish_spin_rewards"));
        }

        // PORTED_RVA: 0x4c8627c
        private static global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward> CreateFinishSpinRewards(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward> result =
                new global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(node.Count);
            foreach (global::System.Collections.Generic.KeyValuePair<string, object> pair in node)
            {
                global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward reward =
                    global::Assets.Core.Models.Description.Description.BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(
                        (global::System.Collections.Generic.IDictionary<string, object>)pair.Value);
                result.Add(int.Parse(pair.Key), reward);
            }
            return result;
        }
    }
}
