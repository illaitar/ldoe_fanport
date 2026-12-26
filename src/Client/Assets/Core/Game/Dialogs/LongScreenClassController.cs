// PORTED_CLASS: Assets.Core.Game.Dialogs.LongScreenClassController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.ScreenScale;
using Assets.Core.Manager;
using Common.ReactCore;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class LongScreenClassController : IController
    {
        private readonly UIScreenResolutionScaler _scaler;
        private readonly VisualElement _root;
        private readonly string _className;

        // PORTED_RVA: 0x4d452bc
        public LongScreenClassController(UIScreenResolutionScaler scaler, VisualElement root, string className)
        {
            _scaler = scaler;
            _root = root;
            _className = className;
        }

        // PORTED_RVA: 0x4d4531c
        public void Activate()
        {
            _scaler.Applied += ApplyScreenState;
            ApplyScreenState();
        }

        // PORTED_RVA: 0x4d453ec
        public void Deactivate()
        {
            _scaler.Applied -= ApplyScreenState;
        }

        // PORTED_RVA: 0x4d453b4
        private void ApplyScreenState()
        {
            _root.EnableInClassList(_className, SystemRequirementHelper.IsLongScreen());
        }
    }
}
