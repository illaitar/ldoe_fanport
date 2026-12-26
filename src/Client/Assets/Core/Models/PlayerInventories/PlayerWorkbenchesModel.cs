// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PlayerWorkbenchesModel
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PlayerWorkbenchesModel : IModel, ISerializableObject, IEnumerable<KeyValuePair<string, IWorkbench>>, IEnumerable
    {
        private readonly Dictionary<string, IWorkbench> _workbenches = new Dictionary<string, IWorkbench>();
        private readonly IEntity _player;

        // PORTED_RVA: 0x5ca0818
        public bool IsSerializable { get; }

        // PORTED_RVA: 0x5ca0820
        public PlayerWorkbenchesModel(IEntity player, References references, IDictionary<string, object> initNode)
        {
            _player = player;
            foreach (string key in initNode.Keys)
            {
                PlayerWorkbenchDescription playerWorkbenchDescription = references.PlayerWorkbenches[key];
                IWorkbenchDescription workbenchDescription = references.Workbenches[playerWorkbenchDescription.Workbench];
                IWorkbench workbench = FactoryManager.Factory.Build<IWorkbench>(
                    workbenchDescription.Type,
                    string.Empty,
                    _player.Context,
                    workbenchDescription,
                    _player.Context.TsNow,
                    initNode.GetNode(key));
                _workbenches.Add(key, workbench);
            }
        }

        // PORTED_RVA: 0x5ca1030
        public bool TryGetExistingPlayerWorkbench(string playerWorkbenchId, out IWorkbench workbench)
        {
            return _workbenches.TryGetValue(playerWorkbenchId, out workbench);
        }

        // PORTED_RVA: 0x5ca1098
        public string GetPlayerWorkbenchId(IWorkbench workbench)
        {
            foreach (KeyValuePair<string, IWorkbench> pair in _workbenches)
            {
                if (pair.Value == workbench)
                {
                    return pair.Key;
                }
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x5ca1208
        public IWorkbench GetOrCreate(string playerWorkbenchId)
        {
            if (_workbenches.TryGetValue(playerWorkbenchId, out IWorkbench workbench))
            {
                return workbench;
            }

            References references = _player.Context.References;
            PlayerWorkbenchDescription playerWorkbenchDescription = references.PlayerWorkbenches[playerWorkbenchId];
            IWorkbenchDescription workbenchDescription = references.Workbenches[playerWorkbenchDescription.Workbench];
            workbench = FactoryManager.Factory.Build<IWorkbench>(
                workbenchDescription.Type,
                string.Empty,
                _player.Context,
                workbenchDescription,
                _player.Context.TsNow,
                EmptyRaw.Default);
            workbench.CreationInit();
            _workbenches.Add(playerWorkbenchId, workbench);
            return workbench;
        }

        // PORTED_RVA: 0x5ca1760
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool nextValue = false;
            foreach (KeyValuePair<string, IWorkbench> pair in _workbenches)
            {
                if (nextValue)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue(pair.Key, pair.Value);
                nextValue = true;
            }

            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5ca1a60
        public IEnumerator<KeyValuePair<string, IWorkbench>> GetEnumerator()
        {
            return _workbenches.GetEnumerator();
        }

        // PORTED_RVA: 0x5ca1af4
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
