// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.EndGame.EndGameShopBlockContainerPool
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Store.EndGame
{
    public sealed class EndGameShopBlockContainerPool
    {
        private readonly Dictionary<string, Stack<PlayerShopCategoryBlockContainer>> _pools;

        // PORTED_RVA: 0x4e15958
        public PlayerShopCategoryBlockContainer TryTake(string prefabKey, Transform parent)
        {
            if (_pools.TryGetValue(prefabKey, out Stack<PlayerShopCategoryBlockContainer> stack) && stack.Count > 0)
            {
                PlayerShopCategoryBlockContainer container = stack.Pop();
                container.transform.SetParent(parent, false);
                container.gameObject.SetActive(true);
                return container;
            }
            return null;
        }

        // PORTED_RVA: 0x4e15a50
        public void Release(string prefabKey, PlayerShopCategoryBlockContainer container)
        {
            container.gameObject.SetActive(false);
            if (!_pools.TryGetValue(prefabKey, out Stack<PlayerShopCategoryBlockContainer> stack))
            {
                stack = new Stack<PlayerShopCategoryBlockContainer>();
                _pools.Add(prefabKey, stack);
            }
            stack.Push(container);
        }

        // PORTED_RVA: 0x4e15b7c
        public void Dispose()
        {
            foreach (Stack<PlayerShopCategoryBlockContainer> stack in _pools.Values)
            {
                while (stack.Count > 0)
                {
                    Object.Destroy(stack.Pop().gameObject);
                }
            }
            _pools.Clear();
        }

        // PORTED_RVA: 0x4e15d94
        public EndGameShopBlockContainerPool()
        {
            _pools = new Dictionary<string, Stack<PlayerShopCategoryBlockContainer>>();
        }
    }
}
