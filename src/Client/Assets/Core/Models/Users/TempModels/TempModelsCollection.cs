// PORTED_CLASS: Assets.Core.Models.Users.TempModels.TempModelsCollection
using System.Collections.Generic;

namespace Assets.Core.Models.Users.TempModels
{
    public class TempModelsCollection
    {
        private Dictionary<string, ITempModel> _models = new Dictionary<string, ITempModel>();

        // PORTED_RVA: 0x5f9391c
        public TempModelsCollection()
        {
        }

        // PORTED_RVA: 0x5f93a24
        public void Add(string id, ITempModel model)
        {
            if (!_models.TryGetValue(id, out _))
            {
                _models[id] = model;
            }
        }

        // PORTED_RVA: 0x687af08
        public T Get<T>(string id) where T : ITempModel, new()
        {
            if (!_models.TryGetValue(id, out ITempModel value))
            {
                value = new T();
                _models[id] = value;
            }
            return (T)value;
        }

        // PORTED_RVA: 0x5f9a1a4
        public void Dispose()
        {
            foreach (KeyValuePair<string, ITempModel> pair in _models)
            {
                pair.Value.Dispose();
            }
            _models.Clear();
        }
    }
}
