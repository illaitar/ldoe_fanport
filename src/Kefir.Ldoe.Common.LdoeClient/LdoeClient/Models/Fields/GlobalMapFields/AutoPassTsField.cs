// PORTED_CLASS: LdoeClient.Models.Fields.GlobalMapFields.AutoPassTsField
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.Autopass.AutopassRewards;

namespace LdoeClient.Models.Fields.GlobalMapFields
{
    public class AutoPassTsField : Field<long>
    {
        private IAutopassRewards _autopass;

        // PORTED_RVA: 0x89b54a4
        public override long Value => _autopass.Ts;

        // PORTED_RVA: 0x89b5048
        public AutoPassTsField(IUpdater<IUserEntity> updater) : base(updater)
        {
            _autopass = updater.Entity.AutopassRewards;
        }

        // PORTED_RVA: 0x89b51a0
        private void OnAutopassUpdated()
        {
            if (_oldValue != _autopass.Ts)
            {
                MarkDirty(_oldValue);
            }
        }

        // PORTED_RVA: 0x89b5280
        public override void AddListener()
        {
            base.AddListener();
            _autopass.Updated += OnAutopassUpdated;
        }

        // PORTED_RVA: 0x89b5390
        public override void RemoveListener()
        {
            base.RemoveListener();
            _autopass.Updated -= OnAutopassUpdated;
        }
    }
}
