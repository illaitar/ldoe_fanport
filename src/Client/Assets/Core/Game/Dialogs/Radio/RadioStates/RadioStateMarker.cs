// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.RadioStateMarker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public class RadioStateMarker
    {
        private class Marker
        {
            public bool Show;
            public float Position;

            // PORTED_RVA: 0x4ed51c8
            public Marker()
            {
            }
        }

        private static Dictionary<string, Marker> Markers = new Dictionary<string, Marker>();
        private readonly RectTransform _parentTransform;
        private readonly RadioDialogMarkerContainer _markerContainer;
        private readonly string _stateKey;
        private readonly float _markerPosition;

        // PORTED_RVA: 0x4ed51c0
        public float MarkerPosition => _markerPosition;

        // PORTED_RVA: 0x4ed4b34
        public RadioStateMarker(string stateKey, RectTransform parentTransform, GameManager manager, RadioStateViewDescription viewDescription)
        {
            _stateKey = stateKey;
            _parentTransform = parentTransform;
            GameObject prefab = manager.LoadManager.GetLoader(LoaderType.Dialogs).Get<GameObject>("prefab_RadioDialogMarker");
            _markerContainer = Object.Instantiate(prefab, parentTransform).GetComponent<RadioDialogMarkerContainer>();
            if (!Markers.TryGetValue(_stateKey, out Marker marker))
            {
                marker = new Marker();
                marker.Position = viewDescription.BarPositions.Count <= 0
                    ? 0f
                    : viewDescription.BarPositions[Random.Range(0, viewDescription.BarPositions.Count)];
                Markers[_stateKey] = marker;
            }

            _markerPosition = marker.Position;
            if (!marker.Show)
            {
                Hide();
            }
            else
            {
                Show();
            }
        }

        // PORTED_RVA: 0x4ed4fb8
        public void SetVisible(bool isVisible)
        {
            if (isVisible)
            {
                Show();
            }
            else
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4ed51d0
        private void Show()
        {
            Markers[_stateKey].Show = true;
            _markerContainer.Root.SetSafeActive(true);
            float width = _parentTransform.rect.width;
            Vector3 localPosition = _markerContainer.RootTransform.localPosition;
            _markerContainer.RootTransform.localPosition = new Vector3(width * Mathf.Clamp01(_markerPosition), localPosition.y, localPosition.z);
        }

        // PORTED_RVA: 0x4ed5308
        private void Hide()
        {
            Markers[_stateKey].Show = false;
            _markerContainer.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4ed53a8
        private static void ResetStatics()
        {
            Markers.Clear();
        }
    }
}
