// PORTED_CLASS: Assets.Core.Models.Versions.VersionsModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Versions
{
    public class VersionsModel : IModel, ISerializableObject
    {
        private readonly Descriptions<VersionDescription> _descriptions;
        private readonly HashSet<string> _activeVersions;
        private readonly HashSet<string> _offeredVersions;

        // PORTED_RVA: 0x5b7c344
        // PORTED_RVA: 0x5b7c3f4
        public event Action<string> Activated;

        // PORTED_RVA: 0x5b7c33c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5b7c4a4
        public VersionsModel(Descriptions<VersionDescription> descriptions, IDictionary<string, object> initNode)
        {
            _descriptions = descriptions;
            _activeVersions = new HashSet<string>(initNode.GetStringList("active"));
            _offeredVersions = new HashSet<string>(initNode.GetStringList("offered"));
        }

        // PORTED_RVA: 0x5b7c5d8
        public void Offer(IEntity entity, VersionDescription versionDescription)
        {
            if (_offeredVersions.Contains(versionDescription.Id))
            {
                return;
            }
            if (versionDescription.Requirement.Check(entity))
            {
                _activeVersions.Add(versionDescription.Id);
                Activated?.Invoke(versionDescription.Id);
            }
            _offeredVersions.Add(versionDescription.Id);
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5b7c7d8
        public bool Check(string version)
        {
            if (!_descriptions[version].Active)
            {
                return false;
            }
            return _activeVersions.Contains(version);
        }

        // PORTED_RVA: 0x5b7c874
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("active", _activeVersions);
            writer.NextValue();
            writer.WriteKeyValue("offered", _offeredVersions);
            writer.WriteDictionaryEnd();
        }
    }
}
