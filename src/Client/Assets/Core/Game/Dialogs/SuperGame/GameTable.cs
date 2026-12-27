// PORTED_CLASS: Assets.Core.Game.Dialogs.SuperGame.GameTable
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.SuperGame
{
    public class GameTable : ControllerBase
    {
        [Space]
        public GameCoin[] Coins;
        [Space]
        public Transform[] WinPos;
        [Space]
        public Transform ListPoint;
        private readonly ActionModel<string> _actionModel;
        private readonly Dictionary<string, GameCoin> _coins;
        private readonly Dictionary<GameCoinType, List<GameCoin>> _openedCoins;
        private List<int> _incomeCoins;
        private readonly StateContainer _winnerState;
        private GameManager _manager;
        private Camera _camera;

        // PORTED_RVA: 0x4dd7e6c
        // PORTED_RVA: 0x4dd7f1c
        public event Action<GameCoinType, double> Win;

        // PORTED_RVA: 0x4dd7fcc
        // PORTED_RVA: 0x4dd807c
        public event Action<GameCoinType, int> OpenCoin;

        public Camera Camera
        {
            // PORTED_RVA: 0x4dd812c
            get => _camera;
        }

        // PORTED_RVA: 0x4dd8134
        public void Init(GameManager manager, List<int> coins)
        {
            _manager = manager;
            _actionModel.Action += OnAction;
            _incomeCoins = coins;
            for (int i = 0; i < Coins.Length; i++)
            {
                string id = i.ToString();
                Coins[i].Init(_manager, _actionModel, _winnerState, id);
                _coins.Add(id, Coins[i]);
            }
            foreach (GameCoinType key in _openedCoins.Keys)
            {
                _openedCoins[key].Clear();
            }
            _winnerState.IsWinner = true;
            _camera = ((BattleController)_manager.GameSceneManager.CurrentScene.SceneController).CameraSystemController.LocationCamera;
            TouchController.OnSimpleTap += SimpleTap;
            StartCoroutine(AnimateInit());
        }

        // PORTED_RVA: 0x4dd8674
        private void SimpleTap(TouchControllerGesture gesture)
        {
            Ray ray = _camera.ScreenPointToRay(gesture.Position);
            if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider != null)
            {
                GameCoin coin = hit.collider.GetComponent<GameCoin>();
                if (coin != null)
                {
                    coin.Click();
                }
            }
        }

        // PORTED_RVA: 0x4dd8608
        private IEnumerator AnimateInit()
        {
            yield return new WaitForSeconds(0.01f);
            for (int i = 0; i < Coins.Length; i++)
            {
                Coins[i].Dropdown();
                yield return new WaitForSeconds((Coins.Length - i) * 0.005f);
            }
            _winnerState.IsWinner = false;
        }

        // PORTED_RVA: 0x4dd87f8
        private void OnAction(string item)
        {
            if (_winnerState.IsWinner)
            {
                return;
            }
            int index = UnityEngine.Random.Range(0, _incomeCoins.Count);
            GameCoinType coinType = (GameCoinType)_incomeCoins[index];
            GameCoin coin = _coins[item];
            List<GameCoin> list = _openedCoins[coinType];
            _incomeCoins.RemoveAt(index);
            list.Add(coin);
            OpenCoin?.Invoke(coinType, list.Count);
            coin.SetOpen(coinType);
            if (CheckWin())
            {
                _winnerState.IsWinner = true;
                Win?.Invoke(coinType, _winnerState.CoinAnimationEndTs);
                StartCoroutine(AnimateWin(list));
            }
        }

        // PORTED_RVA: 0x4dd8b8c
        private IEnumerator AnimateWin(List<GameCoin> openedCoins)
        {
            float wait = Mathf.Max(0f, (float)(_winnerState.CoinAnimationEndTs - _manager.TsNow.Now));
            yield return new WaitForSeconds(wait + 0.85f);
            for (int i = 0; i < Coins.Length; i++)
            {
                if (!openedCoins.Contains(Coins[i]))
                {
                    Coins[i].FlyAway();
                }
            }
            yield return new WaitForSeconds(0.5f);
            List<Transform> winPositions = new List<Transform>(WinPos);
            for (int i = 0; i < openedCoins.Count; i++)
            {
                GameCoin coin = openedCoins[i];
                Transform best = null;
                float bestDist = float.MaxValue;
                foreach (Transform pos in winPositions)
                {
                    float sqrDist = (pos.position - coin.RootTransform.position).sqrMagnitude;
                    if (sqrDist < bestDist)
                    {
                        bestDist = sqrDist;
                        best = pos;
                    }
                }
                winPositions.Remove(best);
                coin.FlyMiddle(i, best.position);
            }
            _manager.SoundManager.PlaySound("sounds_gacha2_slot_stop_common");
        }

        // PORTED_RVA: 0x4dd8a3c
        private bool CheckWin()
        {
            foreach (List<GameCoin> list in _openedCoins.Values)
            {
                if (list.Count >= 3)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4dd8c3c
        public override void Dispose()
        {
            StopAllCoroutines();
            Win = null;
            _actionModel.Action -= OnAction;
            TouchController.OnSimpleTap -= SimpleTap;
            foreach (GameCoin coin in _coins.Values)
            {
                coin.Dispose();
            }
        }

        // PORTED_RVA: 0x4dd8e90
        public GameTable()
        {
            _actionModel = new ActionModel<string>();
            _coins = new Dictionary<string, GameCoin>();
            _openedCoins = new Dictionary<GameCoinType, List<GameCoin>>
            {
                { GameCoinType.Green, new List<GameCoin>() },
                { GameCoinType.Blue, new List<GameCoin>() },
                { GameCoinType.Purple, new List<GameCoin>() },
                { GameCoinType.Red, new List<GameCoin>() }
            };
            _winnerState = new StateContainer();
        }
    }
}
