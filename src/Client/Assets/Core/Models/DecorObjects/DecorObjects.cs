// PORTED_CLASS: Assets.Core.Models.DecorObjects.DecorObjects
using System;
using System.Collections;
using System.Collections.Generic;
using Client.Models.References;
using UnityEngine;

namespace Assets.Core.Models.DecorObjects
{
    public sealed class DecorObjects : IEnumerable<IReadOnlyList<DecorObjectModel>>, IEnumerable
    {
        private readonly Dictionary<string, List<DecorObjectModel>> _modelsById = new Dictionary<string, List<DecorObjectModel>>();

        public event Action<DecorObjectModel> Added;
        public event Action<DecorObjectModel> Removed;

        // PORTED_RVA: 0x5e22240
        public DecorObjects()
        {
        }

        // PORTED_RVA: 0x5e21dd4
        public DecorObjectModel Add(string descriptionId, (Vector3, float)? data, string scenarioId, string pointOfInterestId)
        {
            if (!_modelsById.TryGetValue(descriptionId, out List<DecorObjectModel> list))
            {
                list = new List<DecorObjectModel>();
                _modelsById.Add(descriptionId, list);
            }
            var model = new DecorObjectModel(References.Instance.LocationDecorObjectViews[descriptionId], data);
            list.Add(model);
            CallAdded(model);
            return model;
        }

        // PORTED_RVA: 0x5e2202c
        public void Remove(DecorObjectModel model)
        {
            if (model != null && _modelsById.TryGetValue(model.Description.Id, out List<DecorObjectModel> list) && list.Remove(model))
            {
                if (list.Count == 0)
                {
                    _modelsById.Remove(model.Description.Id);
                }
                Removed?.Invoke(model);
            }
        }

        // PORTED_RVA: 0x5e2213c
        public void Clear()
        {
            _modelsById.Clear();
        }

        // PORTED_RVA: 0x5e22010
        private void CallAdded(DecorObjectModel addedModel)
        {
            Added?.Invoke(addedModel);
        }

        // PORTED_RVA: 0x5e2218c
        public IEnumerator<IReadOnlyList<DecorObjectModel>> GetEnumerator()
        {
            return _modelsById.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x5e2223c
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
