// PORTED_CLASS: Models.Entities.Debug.MetaInfo
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Models.Model.HybridStorageModel;

namespace Models.Entities.Debug
{
    public class MetaInfo : HybridStorageModel
    {
        private readonly StringProperty _lastKnownUid = new StringProperty("last_known_uid");
        private readonly StringProperty _lastKnownHost = new StringProperty("last_known_host");
        private readonly IntProperty _lastKnownWorkerId = new IntProperty("last_known_worker_id");

        // PORTED_RVA: 0x8c3d430
        public MetaInfo(string id, IEntity entity)
            : base(id, entity)
        {
            _data.AddProperty(_lastKnownUid);
            _data.AddProperty(_lastKnownHost);
            _data.AddProperty(_lastKnownWorkerId);
        }
    }
}
