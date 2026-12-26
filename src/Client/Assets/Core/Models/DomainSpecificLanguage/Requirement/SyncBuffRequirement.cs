// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.SyncBuffRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class SyncBuffRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _buff;

        // PORTED_RVA: 0x4779f64
        public SyncBuffRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _buff = global::Extensions.RawNodeExtension.GetString(descrNode, "buff", string.Empty);
        }

        // PORTED_RVA: 0x477a014
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Users.Player player = (global::Assets.Core.Models.Users.Player)entity;
            return player.Context.SyncModels.UserModel.BuffsModel.TryGetModel(_buff, out _);
        }
    }
}
