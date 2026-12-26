// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.DynamicLoadingObjectsModel
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Models.BoolFlags;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Models.Users.LocationObject
{
    public class DynamicLoadingObjectsModel
    {
        private readonly List<string> _loadingObjects = new List<string>();

        // PORTED_RVA: 0x6071a78
        public event Action<string, string, int, IDictionary<string, object>, BoolFlag> NeedLoad;

        // PORTED_RVA: 0x6071b28
        public event Action<string, int, BoolFlag> NeedRemove;

        // PORTED_RVA: 0x6073eac
        public async IAwaiter<Unit> AsyncLoad(string type, string addressablesLink, int objectsPerFrame, IDictionary<string, object> param)
        {
            if (_loadingObjects.Contains(addressablesLink) || NeedLoad == null)
            {
                return Unit.unit;
            }

            _loadingObjects.Add(addressablesLink);
            BoolFlag isLoadFinish = new BoolFlag(false);
            NeedLoad(type, addressablesLink, objectsPerFrame, param, isLoadFinish);
            while (!isLoadFinish.IsActive)
            {
                await Task.Yield();
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x6073fd0
        public async IAwaiter<Unit> AsyncRemove(string key, int numObjectsPerFrame = 10)
        {
            if (!_loadingObjects.Contains(key) || NeedLoad == null)
            {
                return Unit.unit;
            }

            _loadingObjects.Remove(key);
            BoolFlag isRemoveFinish = new BoolFlag(false);
            NeedRemove?.Invoke(key, numObjectsPerFrame, isRemoveFinish);
            while (!isRemoveFinish.IsActive)
            {
                await Task.Yield();
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x6072610
        public void Dispose()
        {
            _loadingObjects.Clear();
        }

        // PORTED_RVA: 0x60740c4
        public DynamicLoadingObjectsModel()
        {
        }
    }
}
