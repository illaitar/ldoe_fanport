// PORTED_CLASS: Assets.Core.Models.Resources.HybridServerVersionedResource
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources.Description;
using Extensions;
using Models.Resources;

namespace Assets.Core.Models.Resources
{
    public class HybridServerVersionedResource : Resource<StaticResourceDescription>
    {
        private long _version;

        // PORTED_RVA: 0x5c14b44
        public override bool IsDefault => _version == 0L;

        // PORTED_RVA: 0x5c14b54
        public HybridServerVersionedResource(string id, StaticResourceDescription description, IDictionary<string, object> initNode, IEntity entity)
            : base(id, description, initNode, entity)
        {
            _version = initNode.GetLong("version", (long)description.Default);
        }

        // PORTED_RVA: 0x5c14c1c
        protected override void InnerSetAmount(double value)
        {
        }

        // PORTED_RVA: 0x5c14c20
        public override double GetAmount()
        {
            (bool found, Framework.Legacy.Ecs.Resource.IResource serverResource) = GetServerResource();
            return found ? serverResource.Amount : 0.0;
        }

        // PORTED_RVA: 0x5c14f68
        public long GetLastChangeAmount()
        {
            (bool found, VersionedResource serverResource) = GetServerVersionedResource();
            if (found && _version < serverResource.Version)
            {
                return serverResource.LastChangeAmount;
            }
            return 0L;
        }

        // PORTED_RVA: 0x5c15090
        public bool UpdateVersion()
        {
            (bool found, VersionedResource serverResource) = GetServerVersionedResource();
            if (found)
            {
                _version = serverResource.Version;
                CallAmountChanged(serverResource.Amount, serverResource.Amount);
            }
            return found;
        }

        // PORTED_RVA: 0x5c14fc4
        public (bool, VersionedResource) GetServerVersionedResource()
        {
            (bool found, Framework.Legacy.Ecs.Resource.IResource serverResource) = GetServerResource();
            if (found && serverResource is VersionedResource versionedResource)
            {
                return (true, versionedResource);
            }
            return (false, null);
        }

        // PORTED_RVA: 0x5c14cdc
        private (bool, Framework.Legacy.Ecs.Resource.IResource) GetServerResource()
        {
            bool found = Entity.Context.SyncModels.UserModel.Resources.TryGetValue(Id, out Framework.Legacy.Ecs.Resource.IResource serverResource);
            return (found, found ? serverResource : null);
        }

        // PORTED_RVA: 0x5c15148
        protected override bool OnSerialize(ISerializeWriter writer)
        {
            if (!IsDefault)
            {
                writer.WriteKeyValue("version", _version);
            }
            return !IsDefault;
        }
    }
}
