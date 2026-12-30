// PORTED_CLASS: Client.Models.RegisterTagRequirementObserverModel
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Sync.Controllers;
using Client.Helpers;
using Models.Message;

namespace Client.Models
{
    public sealed class RegisterTagRequirementObserverModel : IModel, ISerializableObject
    {
        private readonly Player _player;
        private readonly SyncGameManager _syncGameManager;
        private IRequirementObserver _requirementObserver;
        private const string _requirement = "clan_available_level_requirement";

        public bool IsSerializable
        {
            // PORTED_RVA: 0x4a1eb54
            get => false;
        }

        // PORTED_RVA: 0x4a1eb5c
        public RegisterTagRequirementObserverModel(Player player)
        {
            _player = player;
            _syncGameManager = _player.Context.SyncContext.SyncGameManager;
        }

        // PORTED_RVA: 0x4a1ec44
        public void Init()
        {
            if (_syncGameManager.Models.UserModel.IsBattleTagExist)
            {
                return;
            }

            IRequirement requirement = _player.References.Requirements[_requirement].Requirement;
            if (requirement.Check(_player, _player.Context.Arguments))
            {
                SetTag();
                return;
            }
            Attach(requirement);
        }

        // PORTED_RVA: 0x4a1f300
        private void OnRequirementChanged(IRequirementObserver observer)
        {
            if (observer.Check())
            {
                SetTag();
                Detach();
            }
        }

        // PORTED_RVA: 0x4a1ef00
        private void SetTag()
        {
            if (_player?.Context?.SyncContext?.RequestManager?.BtlConnection?.UdpHost?.UdpUserWrapper == null)
            {
                return;
            }
            CoopSyncHelper.SendMessage(
                _player.Context.SyncContext.RequestManager,
                new RegisterTagNoCooldownOnceMessage(_player.Name),
                CoopSyncHelper.MessageTarget.User);
        }

        // PORTED_RVA: 0x4a1f014
        private void Attach(IRequirement requirement)
        {
            _requirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Type, _player, requirement);
            _requirementObserver.Changed += OnRequirementChanged;
            _requirementObserver.Attach();
        }

        // PORTED_RVA: 0x4a1f3c4
        private void Detach()
        {
            if (_requirementObserver == null)
            {
                return;
            }
            _requirementObserver.Changed -= OnRequirementChanged;
            _requirementObserver.Detach();
        }

        // PORTED_RVA: 0x4a1f52c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x4a1f628
        public void Dispose()
        {
            Detach();
        }
    }
}
