// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BunkerDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Models.Builder.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class BunkerDialog : BaseCollectionDialog
    {
        private List<Image> _lights;
        private BunkerContainer _bunkerContainer;
        private Coroutine _accessRoutine;
        private Color32 _completeColor;
        private Color32 _incompleteColor;

        // PORTED_RVA: 0x50257d0
        public override string DialogId
        {
            get => "bunker";
        }

        // PORTED_RVA: 0x5025d28
        public BunkerDialog()
        {
            _completeColor = new Color32(99, 237, 31, 255);
            _incompleteColor = new Color32(200, 50, 35, 255);
        }

        // PORTED_RVA: 0x5025810
        protected override void OnShow()
        {
            _bunkerContainer = InventoryUiController.Container.Get<BunkerContainer>("collection_bunker");
            _container = _bunkerContainer;
            _lights = _bunkerContainer.Lights;
            base.OnShow();
            SetLighted(Collection.IsBuilt);
            UpdateFields();
        }

        // PORTED_RVA: 0x5025a34
        protected override void CollectionOnBuilded(IBuildingCollection collection)
        {
            base.CollectionOnBuilded(collection);
            _accessRoutine = StartCoroutine(AccessToEntry());
        }

        // PORTED_RVA: 0x5025a78
        private IEnumerator AccessToEntry()
        {
            WaitForSeconds wait = new WaitForSeconds(0.5f);
            for (int i = 0; i < _lights.Count; i++)
            {
                if (i != 0)
                {
                    yield return wait;
                }

                _lights[i].SetPreparedColor(_completeColor);
            }

            UpdateFields();
            _accessRoutine = null;
        }

        // PORTED_RVA: 0x5025950
        private void SetLighted(bool state)
        {
            Color32 color = state ? _completeColor : _incompleteColor;
            for (int i = 0; i < _lights.Count; i++)
            {
                _lights[i].SetPreparedColor(color);
            }
        }

        // PORTED_RVA: 0x5025b0c
        private void UpdateFields()
        {
            _bunkerContainer.AccessDeniedLabel.enabled = !Collection.IsCompleted;
            _bunkerContainer.AccessGrantedLabel.enabled = Collection.IsCompleted;
            _container.FinalizeButton.Button.interactable = Collection.IsCompleted;
        }

        // PORTED_RVA: 0x5025ce4
        protected override void InnerDispose()
        {
            if (_accessRoutine != null)
            {
                StopCoroutine(_accessRoutine);
            }

            _accessRoutine = null;
            base.InnerDispose();
        }
    }
}
