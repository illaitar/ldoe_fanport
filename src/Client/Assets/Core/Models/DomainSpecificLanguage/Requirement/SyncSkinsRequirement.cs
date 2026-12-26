// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.SyncSkinsRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class SyncSkinsRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _group;
        private readonly string _skin;

        // PORTED_RVA: 0x477a914
        public string Group => _group;

        // PORTED_RVA: 0x477a91c
        public string Skin => _skin;

        // PORTED_RVA: 0x477a924
        public SyncSkinsRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _group = global::Extensions.RawNodeExtension.GetString(descrNode, "group", string.Empty);
            _skin = global::Extensions.RawNodeExtension.GetString(descrNode, "skin", string.Empty);
        }

        // PORTED_RVA: 0x477aa0c
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::LdoeClient.Models.Skins.ISkinsModel skinsModel = global::Assets.Core.Manager.GameManager.Instance.SyncGameManager.Models.UserModel.SkinsModel;
            global::LdoeClient.Models.Skins.ISkinGroupModel groupModel;
            switch (_group)
            {
                case "backpack":
                    groupModel = skinsModel.GetBackpackSkinGroupModel();
                    break;
                case "underwear":
                    groupModel = skinsModel.GetUnderwearSkinGroupModel();
                    break;
                case "bike":
                    groupModel = skinsModel.GetBikeSkinGroupModel();
                    break;
                default:
                    return false;
            }

            if (groupModel == null)
            {
                return false;
            }

            return groupModel.GetSkin(_skin).IsUnlocked;
        }
    }
}
