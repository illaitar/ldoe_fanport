// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.GasStation.MechanicBoxDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.GasStation
{
    public class MechanicBoxDescription : Description
    {
        // PORTED_RVA: 0x50ce008
        public IResource Resource { get; }

        // PORTED_RVA: 0x50ce010
        public IResource ResourceMax { get; }

        // PORTED_RVA: 0x50ce018
        public IReward Reward { get; }

        // PORTED_RVA: 0x50ce020
        public List<string> PriceStackIds { get; }

        // PORTED_RVA: 0x50ce028
        public Dictionary<string, string> StackImages { get; }

        // PORTED_RVA: 0x50ce030
        public string RewardIcon { get; }

        // PORTED_RVA: 0x50ce038
        public string RewardStackId { get; }

        // PORTED_RVA: 0x50ce040
        public string RewardCaption { get; }

        // PORTED_RVA: 0x50ce048
        public string RewardDescription { get; }

        // PORTED_RVA: 0x50ce050
        public string StackToResourceConvertorId { get; }

        // PORTED_RVA: 0x50ce058
        public string FinishProgressBarImage { get; }

        // PORTED_RVA: 0x50ce060
        public ILabel FinishProgressBarLabel { get; }

        // PORTED_RVA: 0x50ce068
        public MechanicBoxDescription(GameManager manager, string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Resource = manager.Player.Resources[descrNode.GetString("resource", string.Empty)];
            ResourceMax = manager.Player.Resources[descrNode.GetString("resource_max", string.Empty)];
            Reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
            PriceStackIds = descrNode.GetStringList("price_stack_ids");
            StackImages = descrNode.GetDictionaryStringString("stack_images");
            RewardIcon = descrNode.GetString("reward_icon", string.Empty);
            RewardStackId = descrNode.GetString("reward_stack_id", string.Empty);
            RewardCaption = descrNode.GetString("reward_caption", string.Empty);
            RewardDescription = descrNode.GetString("reward_description", string.Empty);
            StackToResourceConvertorId = descrNode.GetString("stack_to_resource_convertor_id", string.Empty);
            FinishProgressBarImage = descrNode.GetString("finish_progress_bar_image", string.Empty);
            IDictionary<string, object> labelNode = descrNode.GetNode("finish_progress_bar_label");
            FinishProgressBarLabel = FactoryManager.Factory.Build<ILabel>(labelNode.GetString("type", string.Empty), labelNode);
        }
    }
}
