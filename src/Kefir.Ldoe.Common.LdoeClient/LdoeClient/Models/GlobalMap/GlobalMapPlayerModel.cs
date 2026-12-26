// PORTED_CLASS: LdoeClient.Models.GlobalMap.GlobalMapPlayerModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.Fields.Predicted;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.BattleDescription;
using Models.Model.MapPoint;
using Models.Model.MapTransport;

namespace LdoeClient.Models.GlobalMap
{
    public class GlobalMapPlayerModel : IGlobalMapUserModel, ITaggedModel, IListener
    {
        private readonly IUserEntity _entity;
        private readonly IPredictionUpdater<IUserEntity> _updater;
        private readonly IPredictedField<long> _startTransitionTs;
        private readonly IPredictedField<long> _endTransitionTs;
        private readonly IPredictedField<IMapPointDescription> _currentPoint;
        private readonly IPredictedField<IMapPointDescription> _targetPoint;
        private readonly IPredictedField<IMapTransportDescription> _mapTransport;

        // PORTED_RVA: 0x8993cdc
        // PORTED_RVA: 0x8993d8c
        public event Action<IMapTransportDescription, IMapTransportDescription> TransportChanged;

        // PORTED_RVA: 0x8993e3c
        // PORTED_RVA: 0x8993eec
        public event Action<IMapPointDescription, IMapPointDescription> CurrentPointChanged;

#pragma warning disable 0067
        // PORTED_RVA: 0x8993f9c
        // PORTED_RVA: 0x8994038
        public event Action OnlineChanged;

        // PORTED_RVA: 0x89940d4
        // PORTED_RVA: 0x8994170
        public event Action InBattleChanged;
#pragma warning restore 0067

        // PORTED_RVA: 0x8994ed8
        public string Id => _entity.Id;

        // PORTED_RVA: 0x8994f78
        public IClientTagModel TagModel { get; }

        // PORTED_RVA: 0x8994f80
        public long StartTransitionTs => _startTransitionTs.Value;

        // PORTED_RVA: 0x8995024
        public long EndTransitionTs => _endTransitionTs.Value;

        // PORTED_RVA: 0x89950c8
        public IMapPointDescription CurrentPoint => _currentPoint.Value;

        // PORTED_RVA: 0x899516c
        public IMapPointDescription TargetPoint => _targetPoint.Value;

        // PORTED_RVA: 0x8995210
        public IMapTransportDescription MapTransport => _mapTransport.Value;

        // PORTED_RVA: 0x89952b4
        public bool IsOnline => true;

        // PORTED_RVA: 0x89952bc
        public IBattleDescription Battle => null;

        // PORTED_RVA: 0x899420c
        public GlobalMapPlayerModel(IPredictionUpdater<IUserEntity> updater, IClientTagModel tagModel)
        {
            _updater = updater;
            _entity = updater.Entity;
            TagModel = tagModel;
            _startTransitionTs = new LongPredictedField(updater, _entity.MapStartTs);
            _endTransitionTs = new LongPredictedField(updater, _entity.MapEndTs);
            _currentPoint = new SelectedPredictedField<IMapPointDescription>(updater, _entity.CurrentPoint);
            _targetPoint = new SelectedPredictedField<IMapPointDescription>(updater, _entity.TargetPoint);
            _mapTransport = new SelectedPredictedField<IMapTransportDescription>(updater, _entity.Transport);
        }

        // PORTED_RVA: 0x8994684
        public void PredictEndMovement(IMapPointDescription userTargetPoint)
        {
            ClientLogger.LogFormat("PredictEndMovement: {0}", TagModel.BattleTag);
            _mapTransport.Predict(null);
            _targetPoint.Predict(null);
            _currentPoint.Predict(userTargetPoint);
            _startTransitionTs.Predict(0L);
            _endTransitionTs.Predict(0L);
            _updater.CompletePrediction();
        }

        // PORTED_RVA: 0x8994a6c
        public void ClearMovePrediction()
        {
            ClientLogger.LogFormat("ClearMovePrediction: {0}", TagModel.BattleTag);
            _currentPoint.ClearPrediction();
            _targetPoint.ClearPrediction();
            _mapTransport.ClearPrediction();
            _startTransitionTs.ClearPrediction();
            _endTransitionTs.ClearPrediction();
            _updater.CompletePrediction();
        }

        // PORTED_RVA: 0x8994e50
        private void OnCurrentPointChanged(string entityId, IMapPointDescription oldValue, IMapPointDescription newValue)
        {
            CallCurrentPointChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8994e94
        private void OnTransportChanged(string entityId, IMapTransportDescription oldValue, IMapTransportDescription newValue)
        {
            CallTransportChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8994ebc
        private void CallTransportChanged(IMapTransportDescription oldValue, IMapTransportDescription newValue)
        {
            TransportChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x8994e78
        private void CallCurrentPointChanged(IMapPointDescription oldValue, IMapPointDescription newValue)
        {
            CurrentPointChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x89952c4
        public void AddListener()
        {
            _startTransitionTs.AddListener();
            _endTransitionTs.AddListener();
            _currentPoint.ValueChanged += OnCurrentPointChanged;
            _currentPoint.AddListener();
            _targetPoint.AddListener();
            _mapTransport.ValueChanged += OnTransportChanged;
            _mapTransport.AddListener();
        }

        // PORTED_RVA: 0x8995664
        public void RemoveListener()
        {
            _startTransitionTs.RemoveListener();
            _endTransitionTs.RemoveListener();
            _currentPoint.ValueChanged -= OnCurrentPointChanged;
            _currentPoint.RemoveListener();
            _targetPoint.RemoveListener();
            _mapTransport.ValueChanged -= OnTransportChanged;
            _mapTransport.RemoveListener();
        }
    }
}
