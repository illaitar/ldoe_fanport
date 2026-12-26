// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers.WallPipeTypes
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using UnityEngine;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers
{
    [CreateAssetMenu(menuName = "ScriptableObjects/WallPipeTypes")]
    public class WallPipeTypes : PipeTypes
    {
        [SerializeField]
        private List<PipeVisualExtraSettings> _extras;
        private Dictionary<PipeType, PipeVisualExtraSettings> _extraSettings;

        // PORTED_RVA: 0x5d2b128
        public PipeVisualExtraSettings GetExtraSettings(PipeType pipeType)
        {
            return _extraSettings[pipeType];
        }

        // PORTED_RVA: 0x5d2b1a4
        public override void OnAfterDeserialize()
        {
            base.OnAfterDeserialize();
            _extraSettings = new Dictionary<PipeType, PipeVisualExtraSettings>(_extras.Count);
            foreach (PipeVisualExtraSettings extra in _extras)
            {
                _extraSettings[extra.Type] = extra;
            }
        }

        // PORTED_RVA: 0x5d2b390
        public WallPipeTypes()
        {
        }
    }
}
