// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory.ExplorationPalletContainer
using System.Linq;
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory
{
    public class ExplorationPalletContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IStringPropertiesComponentContainer
    {
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory.StateDragBoxPair> _stateDragBoxPairs;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.UI.State.StateElementBase> _stateElements;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::UnityEngine.Renderer> _lidRenderers;
        private global::UnityEngine.MaterialPropertyBlock _propertyBlock;

        // PORTED_RVA: 0x4b008f4
        public void UpdateView(global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::System.Collections.Generic.List<string> propertiesIds)
        {
            for (int i = 0; i < _stateElements.Count && i < propertiesIds.Count && i < _lidRenderers.Count; i++)
            {
                string value = locationObject.GetProperty<global::Assets.Core.Models.Property.StringProperty>(propertiesIds[i]).Value;
                if (!string.IsNullOrEmpty(value))
                {
                    global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectView dragBoxObjectView = locationObject.Context.References.DragBoxObjectViews[value];
                    global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory.StateDragBoxPair stateDragBoxPair = _stateDragBoxPairs.FirstOrDefault(pair => pair.DragBoxPrefabBundle == dragBoxObjectView.PrefabBundle);
                    if (stateDragBoxPair != null)
                    {
                        _stateElements[i].gameObject.SetSafeActive(true);
                        _stateElements[i].State = stateDragBoxPair.StateIndex;
                        global::Assets.Core.Game.Battle.Equipment.LidIconSetterDragBoxExtension.SetLidIcon(dragBoxObjectView, _lidRenderers[i], ref _propertyBlock, locationObject.Context.LoadManager);
                        continue;
                    }
                }
                _stateElements[i].gameObject.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4b00c30
        public ExplorationPalletContainer()
        {
        }
    }
}
