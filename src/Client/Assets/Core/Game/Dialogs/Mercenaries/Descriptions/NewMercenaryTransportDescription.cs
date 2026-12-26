// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryTransportDescription
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.BattlerGarage;
using Assets.Core.Game.Dialogs.BattlerGarage.Modules;
using Assets.Core.Models.Description;
using Extensions;
using Models.Model.Battler.Transport.Data;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class NewMercenaryTransportDescription : Description
    {
        public string Name { get; }
        public string Icon { get; }
        public int Rarity { get; }
        public IList<BattlerTransportStatDescription> Stats { get; }
        public IList<BattlerTransportPreviewDescription> Previews { get; }
        public IList<BattlerTransportCollectionDescription> Collections { get; }
        public Descriptions<BattlerTransportAvatarSpawnDescription> AvatarSlots { get; }
        public IList<BattlerTransportModuleDescription> Modules { get; }
        public Descriptions<BattlerTransportMercenarySlotDescription> MercenariesSlots { get; }

        // PORTED_RVA: 0x4fca3a8
        public NewMercenaryTransportDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", "");
            Icon = descrNode.GetString("icon", "");
            Rarity = descrNode.GetInt("rarity", 0);
            Stats = CreateDescriptionList(descrNode.GetNodeList("stats"), node => new BattlerTransportStatDescription(string.Empty, node));
            Previews = CreateDescriptionList(descrNode.GetNodeList("previews"), node => new BattlerTransportPreviewDescription(node));
            Collections = CreateDescriptionList(descrNode.GetNodeList("collections"), node => new BattlerTransportCollectionDescription(string.Empty, node));
            AvatarSlots = CreateDescriptions<BattlerTransportAvatarSpawnDescription>(descrNode.GetNode("avatar_spawn_slots"));
            Modules = CreateDescriptionList(descrNode.GetNodeList("modules"), node => new BattlerTransportModuleDescription(string.Empty, node));
            MercenariesSlots = CreateDescriptions<BattlerTransportMercenarySlotDescription>(descrNode.GetNode("mercenaries_slots"));
        }

        // PORTED_RVA: 0x4fca944
        public BattlerTransportPreviewDescription GetCurrentPreview(IBattlerTransport transport)
        {
            int grade = transport.Grade.Value;
            BattlerTransportPreviewDescription result = Previews[0];
            for (int i = 0; i < Previews.Count; i++)
            {
                if (Previews[i].MinAvailableLevel <= grade)
                {
                    result = Previews[i];
                }
            }
            return result;
        }
    }
}
