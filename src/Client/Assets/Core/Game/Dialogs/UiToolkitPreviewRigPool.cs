// PORTED_CLASS: Assets.Core.Game.Dialogs.UiToolkitPreviewRigPool
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class UiToolkitPreviewRigPool
    {
        public const int MaxIdle = 24;
        // PORTED_RVA: 0x4d480e8
        private static readonly List<UiToolkitPreviewRigPool> Pools = new List<UiToolkitPreviewRigPool>();
        private readonly Dictionary<string, Stack<UiToolkitPreviewRig>> _free = new Dictionary<string, Stack<UiToolkitPreviewRig>>();
        private readonly List<ValueTuple<string, UiToolkitPreviewRig>> _idle = new List<ValueTuple<string, UiToolkitPreviewRig>>();
        private readonly Dictionary<string, int> _inUse = new Dictionary<string, int>();
        private int _buildFrame = -1;

        // PORTED_RVA: 0x4d46f80
        // PORTED_RVA: 0x4d46f88
        public Func<string, float> IdleDistance { get; set; }

        // PORTED_RVA: 0x4d46f90
        public UiToolkitPreviewRigPool()
        {
            Pools.Add(this);
        }

        // PORTED_RVA: 0x4d47028
        public static void SceneUnload()
        {
            for (int i = 0; i < Pools.Count; i++)
            {
                Pools[i].DestroyRigs();
            }

            Pools.Clear();
        }

        // PORTED_RVA: 0x4d475d0
        public UiToolkitPreviewRig TakeBuilt(string rigKey, string rewardKey)
        {
            int index = FindIdle(rigKey, rewardKey);
            if (index < 0)
            {
                return null;
            }

            UiToolkitPreviewRig rig = _idle[index].Item2;
            _idle.RemoveAt(index);
            if (rig.IsDestroyed)
            {
                return null;
            }

            MarkInUse(rewardKey);
            return rig;
        }

        // PORTED_RVA: 0x4d47918
        public UiToolkitPreviewRig TakeFree(string rigKey)
        {
            if (_free.TryGetValue(rigKey, out Stack<UiToolkitPreviewRig> stack))
            {
                while (stack.Count > 0)
                {
                    UiToolkitPreviewRig rig = stack.Pop();
                    if (!rig.IsDestroyed)
                    {
                        return rig;
                    }
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4d4787c
        public void MarkInUse(string rewardKey)
        {
            if (!string.IsNullOrEmpty(rewardKey))
            {
                _inUse.TryGetValue(rewardKey, out int count);
                _inUse[rewardKey] = count + 1;
            }
        }

        // PORTED_RVA: 0x4d479ec
        public bool HasModel(string rigKey, string rewardKey)
        {
            if (_inUse.TryGetValue(rewardKey, out int count) && count > 0)
            {
                return true;
            }

            return FindIdle(rigKey, rewardKey) >= 0;
        }

        // PORTED_RVA: 0x4d47a78
        public float GetFarthestIdleDistance()
        {
            if (IdleDistance == null)
            {
                return 0f;
            }

            float farthest = 0f;
            for (int i = 0; i < _idle.Count; i++)
            {
                float distance = IdleDistance(_idle[i].Item2.RewardKey);
                if (distance > farthest)
                {
                    farthest = distance;
                }
            }

            return farthest;
        }

        // PORTED_RVA: 0x4d47c10
        public void Return(string rigKey, UiToolkitPreviewRig rig)
        {
            if (rig != null)
            {
                ReleaseInUse(rig.RewardKey);
                AddIdle(rigKey, rig);
            }
        }

        // PORTED_RVA: 0x4d47f7c
        public void AddBuilt(string rigKey, UiToolkitPreviewRig rig)
        {
            AddIdle(rigKey, rig);
        }

        // PORTED_RVA: 0x4d47f80
        public bool TryTakeBuildFrame()
        {
            int frameCount = Time.frameCount;
            if (_buildFrame == frameCount)
            {
                return false;
            }

            _buildFrame = frameCount;
            return true;
        }

        // PORTED_RVA: 0x4d4717c
        public void DestroyRigs()
        {
            foreach (KeyValuePair<string, Stack<UiToolkitPreviewRig>> pair in _free)
            {
                while (pair.Value.Count > 0)
                {
                    UiToolkitPreviewRig rig = pair.Value.Pop();
                    if (!rig.IsDestroyed)
                    {
                        rig.Destroy();
                    }
                }
            }

            _free.Clear();
            for (int i = 0; i < _idle.Count; i++)
            {
                UiToolkitPreviewRig rig = _idle[i].Item2;
                if (!rig.IsDestroyed)
                {
                    rig.Destroy();
                }
            }

            _idle.Clear();
            _inUse.Clear();
        }

        // PORTED_RVA: 0x4d47d20
        private void AddIdle(string rigKey, UiToolkitPreviewRig rig)
        {
            if (rig.IsDestroyed)
            {
                return;
            }

            if (_idle.Count >= MaxIdle)
            {
                int victimIndex = FindReleased();
                ValueTuple<string, UiToolkitPreviewRig> victim = _idle[victimIndex];
                _idle.RemoveAt(victimIndex);
                if (!victim.Item2.IsDestroyed)
                {
                    victim.Item2.Clear();
                    if (!_free.TryGetValue(victim.Item1, out Stack<UiToolkitPreviewRig> stack))
                    {
                        stack = new Stack<UiToolkitPreviewRig>();
                        _free.Add(victim.Item1, stack);
                    }

                    stack.Push(victim.Item2);
                }
            }

            _idle.Add(new ValueTuple<string, UiToolkitPreviewRig>(rigKey, rig));
        }

        // PORTED_RVA: 0x4d47fc4
        private int FindReleased()
        {
            if (IdleDistance == null)
            {
                return 0;
            }

            int bestIndex = 0;
            float bestDistance = IdleDistance(_idle[0].Item2.RewardKey);
            for (int i = 1; i < _idle.Count; i++)
            {
                float distance = IdleDistance(_idle[i].Item2.RewardKey);
                if (distance > bestDistance)
                {
                    bestDistance = distance;
                    bestIndex = i;
                }
            }

            return bestIndex;
        }

        // PORTED_RVA: 0x4d4777c
        private int FindIdle(string rigKey, string rewardKey)
        {
            for (int i = _idle.Count - 1; i >= 0; i--)
            {
                ValueTuple<string, UiToolkitPreviewRig> entry = _idle[i];
                if (entry.Item1 == rigKey && entry.Item2.RewardKey == rewardKey)
                {
                    return i;
                }
            }

            return -1;
        }

        // PORTED_RVA: 0x4d47c4c
        private void ReleaseInUse(string rewardKey)
        {
            if (string.IsNullOrEmpty(rewardKey) || !_inUse.TryGetValue(rewardKey, out int count))
            {
                return;
            }

            if (count <= 1)
            {
                _inUse.Remove(rewardKey);
                return;
            }

            _inUse[rewardKey] = count - 1;
        }

        // PORTED_RVA: 0x4d4809c
        private static void ResetStatics()
        {
            Pools.Clear();
        }
    }
}
