// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.JobLocationComponentBase`1
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public abstract class JobLocationComponentBase<T> : IJobLocationComponent, ILocationComponent, IModel, ISerializableObject where T : ILocationComponentDescription
    {
        private string _workerUid;
        private bool _isSerializable;

        // PORTED_RVA: 0x6dff7d0
        public T Description { get; }
        // PORTED_RVA: 0x6dff7d8
        public LocationModel Location { get; }

        // PORTED_RVA: 0x6dff7e0
        public bool IsSerializable => Description.Serializable && !string.IsNullOrEmpty(_workerUid);

        // PORTED_RVA: 0x6dff8a4
        public string Worker => _workerUid;

        // PORTED_RVA: 0x6dff8ac
        protected JobLocationComponentBase(T description, LocationModel location, IDictionary<string, object> initNode)
        {
            Description = description;
            Location = location;
            _workerUid = initNode.GetString("worker", string.Empty);
        }

        // PORTED_RVA: 0x6dff968
        public void SetAttachedWorker(string workerUid)
        {
            _workerUid = workerUid;
        }

        // PORTED_RVA: 0x6dff970
        public void ClearWorker()
        {
            _workerUid = string.Empty;
        }

        // PORTED_RVA: 0x6dff98c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("worker", _workerUid);
            OnSerialize(writer);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x6dffb28
        public ILocationComponentDescription GetDescription()
        {
            return Description;
        }

        // PORTED_RVA: 0x6dffb30
        public void InitFromDescription()
        {
        }

        protected abstract void OnSerialize(ISerializeWriter writer);
    }
}
