// PORTED_CLASS: Assets.Core.Game.Battle.Location.ThrowableItems.DestroySfxPool
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.ThrowableItems
{
    public class DestroySfxPool : global::System.IDisposable
    {
        private readonly global::UnityEngine.Transform _parent;
        private readonly global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Queue<global::Assets.Core.Any.SfxController>> _pools = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Queue<global::Assets.Core.Any.SfxController>>();

        // PORTED_RVA: 0x4ac2cf0
        public DestroySfxPool(global::UnityEngine.Transform parent)
        {
            _parent = parent;
        }

        // PORTED_RVA: 0x4ac2d8c
        public global::Assets.Core.Any.SfxController Take(string key, global::Assets.Core.Any.SfxController template)
        {
            if (_pools.TryGetValue(key, out global::System.Collections.Generic.Queue<global::Assets.Core.Any.SfxController> queue))
            {
                while (queue.Count > 0)
                {
                    global::Assets.Core.Any.SfxController sfx = queue.Dequeue();
                    if (sfx != null)
                    {
                        sfx.GameObject.SetActive(true);
                        return sfx;
                    }
                }
            }
            return global::UnityEngine.Object.Instantiate(template.GameObject, _parent).GetComponent<global::Assets.Core.Any.SfxController>();
        }

        // PORTED_RVA: 0x4ac2f08
        public void Release(string key, global::Assets.Core.Any.SfxController sfx)
        {
            if (sfx == null)
            {
                return;
            }
            sfx.GameObject.SetActive(false);
            if (!_pools.TryGetValue(key, out global::System.Collections.Generic.Queue<global::Assets.Core.Any.SfxController> queue))
            {
                queue = new global::System.Collections.Generic.Queue<global::Assets.Core.Any.SfxController>();
                _pools.Add(key, queue);
            }
            queue.Enqueue(sfx);
        }

        // PORTED_RVA: 0x4ac3068
        public void Dispose()
        {
            foreach (global::System.Collections.Generic.Queue<global::Assets.Core.Any.SfxController> queue in _pools.Values)
            {
                while (queue.Count > 0)
                {
                    global::Assets.Core.Any.SfxController sfx = queue.Dequeue();
                    if (sfx != null)
                    {
                        global::Assets.Core.Game.Battle.Location.GeneratorController.GeneratorController.SafeDestroy(sfx.GameObject);
                    }
                }
            }
            _pools.Clear();
        }
    }
}
