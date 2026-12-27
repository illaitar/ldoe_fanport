// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class MercenaryDescription : global::Assets.Core.Models.Description.Description
    {
        public string AvatarId { get; }
        public string Name { get; }
        public string Description { get; }
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement UnlockRequirement { get; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Dialogs.Barracks.MercenaryStatDescription> Stats { get; }

        // PORTED_RVA: 0x52bff84
        public MercenaryDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            AvatarId = global::Extensions.RawNodeExtension.GetString(descrNode, "avatar_id", "");
            Name = global::Extensions.RawNodeExtension.GetString(descrNode, "name", "");
            Description = global::Extensions.RawNodeExtension.GetString(descrNode, "description", "");
            UnlockRequirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(global::Extensions.RawNodeExtension.GetNode(descrNode, "unlock_requirement"));
            Stats = CreateDescriptions<global::Assets.Core.Game.Dialogs.Barracks.MercenaryStatDescription>(global::Extensions.RawNodeExtension.GetNode(descrNode, "stats"));
        }

        // PORTED_RVA: 0x52c0144
        public global::System.Collections.Generic.IEnumerable<global::System.ValueTuple<global::Assets.Core.Models.Resources.Description.IResourceDescription, double>> GetStats(global::Assets.Core.Models.Entity.EntityContext context)
        {
            var avatar = context.References.Avatars[AvatarId];
            foreach (var stat in context.References.Stats)
            {
                yield return (stat.Value, avatar.Stats[stat.Key].Generate(context.Player));
            }
            foreach (var stat in avatar.StatDescriptions)
            {
                yield return (stat.Value, avatar.Stats[stat.Key].Generate(context.Player));
            }
        }
    }
}
