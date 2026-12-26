// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.BunkerSceneController
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Game.Scenes;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker
{
    public class BunkerSceneController : SceneControllerBase
    {
        public BunkerSceneContainer Container;
        private BattleController _battleController;
        private bool _updateRoofProcess;
        private bool _updateRoofRequest;
        private HashSet<int> _roofKeys = new HashSet<int>();
        private Vector3 _updateRoofStartPosition;

        // PORTED_RVA: 0x4b83f64
        public void Init(GameManager manager, BattleController battleController)
        {
            base.Init(manager);
            _battleController = battleController;
            _manager.Context.InputModel.StateMachine.SetState(InputState.Battle);
            IRequirement requirement = _manager.References.Requirements["bunker_a_hardmode"].Requirement;
            Container.BakeVertexLight.Init(manager, battleController, requirement.Check(_manager.Player));
            MinimapIconController[] componentsInChildren = transform.GetComponentsInChildren<MinimapIconController>();
            for (int i = 0; i < componentsInChildren.Length; i++)
            {
                componentsInChildren[i].Init();
            }
        }

        // PORTED_RVA: 0x4b841ec
        protected override void OnInit(GameManager manager)
        {
        }

        // PORTED_RVA: 0x4b841f0
        public void Update()
        {
            if (InitedController && _updateRoofRequest && !_updateRoofProcess)
            {
                StartCoroutine(UpdateRoofProcess());
                _updateRoofRequest = false;
            }
        }

        // PORTED_RVA: 0x4b842a0
        public void ChangeDoorStatus(int coordsKey, bool opened)
        {
            if (opened)
            {
                if (!Container.WallsGrid.Contains(coordsKey))
                {
                    return;
                }
                Container.WallsGrid.Remove(coordsKey);
            }
            else
            {
                if (Container.WallsGrid.Contains(coordsKey))
                {
                    return;
                }
                Container.WallsGrid.Add(coordsKey);
            }
            UpdateRoof();
        }

        // PORTED_RVA: 0x4b843fc
        public void UpdateRoof()
        {
            _updateRoofStartPosition = GetPlayerSpawnMarker();
            _updateRoofRequest = true;
        }

        // PORTED_RVA: 0x4b84420
        private Vector3 GetPlayerSpawnMarker()
        {
            return _battleController.GetEnterSlot(_manager.Player.GlobalMapMovement.EntranceSlot).Value.Position;
        }

        // PORTED_RVA: 0x4b84234
        private IEnumerator UpdateRoofProcess()
        {
            _updateRoofProcess = true;
            BunkerSceneRoofChecker checker = new BunkerSceneRoofChecker(_updateRoofStartPosition, Container.WallsGrid, Container.WallsGridSizeX, Container.WallsGridSizeZ);
            checker.Start();
            yield return checker.WaitFor();
            _roofKeys = checker.GetResult();
            GenerateRoof();
            _updateRoofProcess = false;
        }

        // PORTED_RVA: 0x4b84514
        private void GenerateRoof()
        {
            foreach (BunkerSceneObjectController item in Container.Roof)
            {
                bool active = _roofKeys.Contains(item.CoordsKey);
                item.Controller.CachedGo.SetSafeActive(active);
            }
            foreach (BunkerSceneCombinedRoof item2 in Container.CombinedRoof)
            {
                bool active2 = false;
                foreach (int coordsKey in item2.CoordsKeys)
                {
                    if (_roofKeys.Contains(coordsKey))
                    {
                        active2 = true;
                        break;
                    }
                }
                item2.CombinedObject.SetActive(active2);
            }
        }

        // PORTED_RVA: 0x4b84930
        public override void Dispose()
        {
            StopAllCoroutines();
            Container.BakeVertexLight.Dispose();
        }

        // PORTED_RVA: 0x4b84964
        public BunkerSceneController()
        {
        }
    }
}
