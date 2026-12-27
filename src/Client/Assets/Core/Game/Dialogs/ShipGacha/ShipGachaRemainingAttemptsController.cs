// PORTED_CLASS: Assets.Core.Game.Dialogs.ShipGacha.ShipGachaRemainingAttemptsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.Controllers.Gacha.DotaGacha.DataProvider;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ShipGacha
{
    public class ShipGachaRemainingAttemptsController : ControllerBase
    {
        [SerializeField]
        private List<StateImage> _containersImagesStates;

        private GameManager _manager;
        private IShopDotaGachaControllerProvider _dataProvider;
        private IAmount _attemptsPoolAmount;

        // PORTED_RVA: 0x4e2af58
        public void Init(GameManager manager, IShopDotaGachaControllerProvider dataProvider, IAmount attemptsPoolAmount)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _dataProvider = dataProvider;
            _attemptsPoolAmount = attemptsPoolAmount;
            AddListeners();
        }

        // PORTED_RVA: 0x4e2a898
        public void UpdateView()
        {
            DrawAttempts();
        }

        // PORTED_RVA: 0x4e2b71c
        private void AddListeners()
        {
            _dataProvider.OnCountChanged += OnAttemptsCountChanged;
        }

        // PORTED_RVA: 0x4e2baf4
        private void OnAttemptsCountChanged()
        {
            DrawAttempts();
        }

        // PORTED_RVA: 0x4e2b810
        private void DrawAttempts()
        {
            int attemptsPool = (int)_attemptsPoolAmount.Generate(_manager.Player, _manager.EntityContext.Arguments);
            for (int i = 0; i < _dataProvider.Count && i < _containersImagesStates.Count; i++)
            {
                _containersImagesStates[i].State = 1;
            }

            for (int i = _dataProvider.Count; i < attemptsPool && i < _containersImagesStates.Count; i++)
            {
                _containersImagesStates[i].State = 0;
            }

            for (int i = attemptsPool; i < _containersImagesStates.Count; i++)
            {
                _containersImagesStates[i].State = 2;
            }
        }

        // PORTED_RVA: 0x4e2baf8
        private void RemoveListeners()
        {
            _dataProvider.OnCountChanged -= OnAttemptsCountChanged;
        }

        // PORTED_RVA: 0x4e2bbec
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            RemoveListeners();
        }

        // PORTED_RVA: 0x4e2bc14
        public ShipGachaRemainingAttemptsController()
        {
        }
    }
}
