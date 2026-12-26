// PORTED_CLASS: Assets.Core.Game.UI.State.StateGroupIphoneX
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public class StateGroupIphoneX : StateGroup
    {
        private bool _inited;

        // PORTED_RVA: 0x4800c3c
        private void Awake()
        {
            if (!_inited)
            {
                InitState();
            }

            OutputController outputController = GameManager.Instance != null ? GameManager.Instance.OutputController : null;
            if (outputController != null)
            {
                outputController.ResolutionChanged += OnResolutionChanged;
            }
        }

        // PORTED_RVA: 0x4800e48
        private void OnDestroy()
        {
            OutputController outputController = GameManager.Instance != null ? GameManager.Instance.OutputController : null;
            if (outputController != null)
            {
                outputController.ResolutionChanged -= OnResolutionChanged;
            }
        }

        // PORTED_RVA: 0x4800f9c
        private void OnResolutionChanged(Vector2Int resolution)
        {
            InitState();
        }

        // PORTED_RVA: 0x4800da0
        private void InitState()
        {
            if (Platform.CurrentLdoePlatform == LdoePlatform.Pc)
            {
                return;
            }

            if (SystemRequirementHelper.IsIpadScreen())
            {
                State = 2;
            }
            else
            {
                State = SystemRequirementHelper.IsLongScreen() ? 0 : 1;
            }

            _inited = true;
        }

        // PORTED_RVA: 0x4800fa0
        public StateGroupIphoneX()
        {
        }
    }
}
