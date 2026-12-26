// PORTED_CLASS: Models.Model.DormitoryMember.DormitoryMember
using System;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.References;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Model.BattleDescription;
using Models.Model.MapPoint;
using Models.Model.MapPointMember;
using Models.Model.MapTransport;

namespace Models.Model.DormitoryMember
{
    public class DormitoryMember : Framework.Legacy.Ecs.Model.Model, IDormitoryMember, IMapPointMember, IModel, IProperty, IIdentified
    {
        private readonly StringProperty _tagName = new StringProperty("tag_name");
        private readonly LongProperty _tagIndex = new LongProperty("tag_index", 0L);
        private readonly ReferenceProperty<IMapPointDescription> _currentPoint;
        private readonly ReferenceProperty<IMapPointDescription> _targetPoint;
        private readonly ReferenceProperty<IMapTransportDescription> _transport;
        private readonly LongProperty _mapStartTs = new LongProperty("map_start_ts", 0L);
        private readonly LongProperty _mapEndTs = new LongProperty("map_end_ts", 0L);
        private readonly ReferenceProperty<IBattleDescription> _battle;
        private readonly LongProperty _onlineTs = new LongProperty("online_ts", 0L);
        private readonly LongProperty _checkTs = new LongProperty("check_ts", 0L);
        private readonly IntProperty _popularity = new IntProperty("popularity", 0);
        private readonly BoolProperty _isApartmentAvailable = new BoolProperty("is_apartment_available", false);

        // PORTED_RVA: 0x8bc2234
        // PORTED_RVA: 0x8bc22d0
        public event Action MapInfoChanged;

        // PORTED_RVA: 0x8bc236c
        // PORTED_RVA: 0x8bc2408
        public event DormitoryMemberLongChangedHandler OnlineTsChanged;

        // PORTED_RVA: 0x8bc24a4
        // PORTED_RVA: 0x8bc2540
        public event DormitoryMemberTagChanged TagChanged;

        // PORTED_RVA: 0x8bc25dc
        // PORTED_RVA: 0x8bc2678
        public event DormitoryMemberIntChanged PopularityChanged;

        // PORTED_RVA: 0x8bc2714
        // PORTED_RVA: 0x8bc27b0
        public event DormitoryMemberBoolChanged IsApartmentAvailableChanged;

        // PORTED_RVA: 0x8bc2884
        public string TagName => _tagName.Value;

        // PORTED_RVA: 0x8bc28cc
        public long TagIndex => _tagIndex.Value;

        // PORTED_RVA: 0x8bc2914
        public long OnlineTs => _onlineTs.Value;

        // PORTED_RVA: 0x8bc295c
        public int Popularity => _popularity.Value;

        // PORTED_RVA: 0x8bc29a4
        public bool IsApartmentAvailable => _isApartmentAvailable.Value;

        // PORTED_RVA: 0x8bc29ec
        public IMapPointDescription CurrentPoint => _currentPoint.Value;

        // PORTED_RVA: 0x8bc2a34
        public IMapPointDescription TargetPoint => _targetPoint.Value;

        // PORTED_RVA: 0x8bc2a7c
        public IMapTransportDescription Transport => _transport.Value;

        // PORTED_RVA: 0x8bc2ac4
        public long MapStartTs => _mapStartTs.Value;

        // PORTED_RVA: 0x8bc2b0c
        public long MapEndTs => _mapEndTs.Value;

        // PORTED_RVA: 0x8bc2b54
        public IBattleDescription Battle => _battle.Value;

        // PORTED_RVA: 0x8bc1470
        public DormitoryMember(string id, IEntity entity)
            : base(id, entity)
        {
            IReferences references = entity.Context.References;
            IReadOnlyCollection<IMapPointDescription> mapPoints = references.Get<IMapPointDescription>("map_points");
            IReadOnlyCollection<IMapTransportDescription> mapTransports = references.Get<IMapTransportDescription>("map_transports");
            IReadOnlyCollection<IBattleDescription> battles = references.Get<IBattleDescription>("battles");
            _currentPoint = new ReferenceProperty<IMapPointDescription>("current_point", mapPoints);
            _targetPoint = new ReferenceProperty<IMapPointDescription>("target_point", mapPoints);
            _transport = new ReferenceProperty<IMapTransportDescription>("transport", mapTransports);
            _battle = new ReferenceProperty<IBattleDescription>("battle", battles);
            _data.AddProperty(_tagName);
            _data.AddProperty(_tagIndex);
            _data.AddProperty(_currentPoint);
            _data.AddProperty(_targetPoint);
            _data.AddProperty(_transport);
            _data.AddProperty(_mapStartTs);
            _data.AddProperty(_mapEndTs);
            _data.AddProperty(_battle);
            _data.AddProperty(_onlineTs);
            _data.AddProperty(_checkTs);
            _data.AddProperty(_popularity);
            _data.AddProperty(_isApartmentAvailable);
            _data.Updated += OnDataUpdated;
            _onlineTs.Updated += OnOnlineTsUpdated;
            _tagName.Updated += OnNameUpdated;
            _tagIndex.Updated += OnIndexChanged;
            _popularity.Updated += OnPopularityUpdated;
            _isApartmentAvailable.Updated += OnIsApartmentAvailableUpdated;
        }

        // PORTED_RVA: 0x8bc284c
        private void OnDataUpdated()
        {
            CallMapInfoChanged();
        }

        // PORTED_RVA: 0x8bc2b9c
        private void OnOnlineTsUpdated(long oldValue, long newValue)
        {
            CallOnlineTsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8bc2bf4
        private void OnIndexChanged(long oldValue, long newValue)
        {
            CallTagChanged(_tagName.Value, _tagName.Value, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bc2cb4
        private void OnNameUpdated(string oldValue, string newValue)
        {
            CallTagChanged(oldValue, newValue, _tagIndex.Value, _tagIndex.Value);
        }

        // PORTED_RVA: 0x8bc2d40
        private void OnPopularityUpdated(int oldValue, int newValue)
        {
            CallPopularityChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8bc2d98
        private void OnIsApartmentAvailableUpdated(bool oldValue, bool newValue)
        {
            CallIsApartmentAvailableChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8bc2868
        private void CallMapInfoChanged()
        {
            MapInfoChanged?.Invoke();
        }

        // PORTED_RVA: 0x8bc2bc8
        private void CallOnlineTsChanged(long oldValue, long newValue)
        {
            OnlineTsChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bc2c80
        private void CallTagChanged(string oldName, string newName, long oldIndex, long newIndex)
        {
            TagChanged?.Invoke(this, oldName, newName, oldIndex, newIndex);
        }

        // PORTED_RVA: 0x8bc2d6c
        private void CallPopularityChanged(int oldValue, int newValue)
        {
            PopularityChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bc2dc8
        private void CallIsApartmentAvailableChanged(bool oldValue, bool newValue)
        {
            IsApartmentAvailableChanged?.Invoke(this, oldValue, newValue);
        }
    }
}
