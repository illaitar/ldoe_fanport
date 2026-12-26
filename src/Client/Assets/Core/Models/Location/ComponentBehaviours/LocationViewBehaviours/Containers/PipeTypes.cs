// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers.PipeTypes
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using UnityEngine;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers
{
    [CreateAssetMenu(menuName = "ScriptableObjects/PipeTypes")]
    public class PipeTypes : ScriptableObject, ISerializationCallbackReceiver
    {
        [SerializeField]
        private List<PipeSettings> _pipes;
        private Dictionary<PipeType, PipeSettings> _pipeSettings;

        // PORTED_RVA: 0x5d23fd0
        public PipeSettings GetPipeSettings(PipeType pipeType)
        {
            return _pipeSettings[pipeType];
        }

        // PORTED_RVA: 0x5d2af18
        public virtual void OnAfterDeserialize()
        {
            _pipeSettings = new Dictionary<PipeType, PipeSettings>(_pipes.Count);
            foreach (PipeSettings pipe in _pipes)
            {
                _pipeSettings[pipe.Type] = pipe;
            }
        }

        // PORTED_RVA: 0x5d2b10c
        public virtual void OnBeforeSerialize()
        {
        }

        // PORTED_RVA: 0x5d2b110
        public PipeTypes()
        {
        }
    }
}
