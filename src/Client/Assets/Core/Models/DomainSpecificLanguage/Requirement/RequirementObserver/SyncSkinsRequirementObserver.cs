// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.SyncSkinsRequirementObserver
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using LdoeClient.Models.Skins;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class SyncSkinsRequirementObserver : RequirementObserver<SyncSkinsRequirement>
    {
        private ISkinModel _skinModel;

        // PORTED_RVA: 0x47c2ae4
        public SyncSkinsRequirementObserver(IEntity entity, SyncSkinsRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c2b44
        protected override void OnAttach()
        {
            ISkinsModel skinsModel = GameManager.Instance.SyncGameManager.Models.UserModel.SkinsModel;
            ISkinGroupModel groupModel;
            switch (_requirement.Group)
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
                    return;
            }
            if (groupModel != null)
            {
                _skinModel = groupModel.GetSkin(_requirement.Skin);
                if (_skinModel != null)
                {
                    _skinModel.UnlockChanged += OnUnlockChanged;
                }
            }
        }

        // PORTED_RVA: 0x47c2fa4
        private void OnUnlockChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47c2fec
        protected override void OnDetach()
        {
            if (_skinModel != null)
            {
                _skinModel.UnlockChanged -= OnUnlockChanged;
            }
        }
    }
}
