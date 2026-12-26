// PORTED_CLASS: LdoeClient.Models.Dormitory.DormitoryModel
using System;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.String;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Chat.ServerModels;
using LdoeClient.Models.Fields;
using LdoeClient.Models.GlobalMap;
using Models.Entities;
using Models.Model.DormitoryRent;
using Models.Model.MapPoint;

namespace LdoeClient.Models.Dormitory
{
    public class DormitoryModel : IDormitoryModel, IMapPointsGetter
    {
        private readonly IUpdater<IUserEntity> _userUpdater;
        private readonly EntityUpdater<IDormitoryEntity> _dormitoryUpdater;
        private readonly IBoolField _connectedField;
        private readonly IChatMessagesModel _chatModel;

        // PORTED_RVA: 0x89ba62c
        // PORTED_RVA: 0x89ba6c8
        public event Action Joined;

        // PORTED_RVA: 0x89ba764
        // PORTED_RVA: 0x89ba800
        public event Action Left;

        // PORTED_RVA: 0x89baf70
        public bool HasDormitory => !string.IsNullOrEmpty(Id.Value);

        // PORTED_RVA: 0x89bacdc
        public IString Id => _userUpdater.Entity.Dormitory;

        // PORTED_RVA: 0x89bb030
        public IDormitoryRent Rent => _userUpdater.Entity.DormitoryRent;

        // PORTED_RVA: 0x89bb14c
        public IModels<IMapPoint> MapPoints => _dormitoryUpdater.Entity.MapPoints;

        // PORTED_RVA: 0x89bb204
        public IChatMessagesModel ChatModel => _chatModel;

        // PORTED_RVA: 0x89ba89c
        public DormitoryModel(IUpdater<IUserEntity> userUpdater, IPredictionUpdater<IUserTempEntity> userTempUpdater, EntityUpdater<IDormitoryEntity> dormitoryUpdater)
        {
            _userUpdater = userUpdater;
            _dormitoryUpdater = dormitoryUpdater;
            _connectedField = new BoolField(userTempUpdater, userTempUpdater.Entity.DormitoryConnected);
            _chatModel = new ChatMessagesModel(dormitoryUpdater.Entity.Chat);
        }

        // PORTED_RVA: 0x89bab04
        private void OnIdChanged(IString model, string oldValue, string newValue)
        {
            if (oldValue != newValue)
            {
                if (string.IsNullOrEmpty(newValue))
                {
                    Left?.Invoke();
                }
                else
                {
                    Joined?.Invoke();
                }
            }
        }

        // PORTED_RVA: 0x89bab6c
        public void AddListeners()
        {
            Id.StringChanged += OnIdChanged;
            _connectedField.AddListener();
        }

        // PORTED_RVA: 0x89badf8
        public void RemoveListeners()
        {
            Id.StringChanged -= OnIdChanged;
            _connectedField.RemoveListener();
        }
    }
}
