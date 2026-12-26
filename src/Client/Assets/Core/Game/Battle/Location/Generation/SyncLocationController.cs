// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.SyncLocationController
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Manager;
using Assets.Core.Models.Sync;
using Assets.Core.Sync.Controllers.Locations;
using Assets.Core.Sync.Views.Battle.Entities;
using Extensions;
using LdoeClient.Models.Battle.SyncLocationModel;
using Models.Maths;
using Models.Model.CharacterDescription;
using Models.Model.ClientLocationDecorationPresetGroupItem;
using Models.Model.ClientLocationDecorationPresetItem;
using Models.Model.Position;
using Models.Model.ProceduralLocationStaticObstacle;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class SyncLocationController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationContainer LocationContainer;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.Sync.SyncLocationViewDescription _locationViewDescription;
        private global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk[,] _chunks;
        private global::Assets.Core.Game.Battle.Location.Generation.SyncLocationControllerGenerator _generator;
        private global::UnityEngine.GameObject _decorationsObject;
        private global::UnityEngine.GameObject _staticObstaclesObject;
        private global::UnityEngine.GameObject _clientDecorationsObject;
        private global::Assets.Core.Sync.Views.BattleEntitiesViewGenerator _battleEntitiesViewGenerator;
        private global::LdoeClient.Models.Battle.SyncLocationModel.ISyncLocationModel _locationModel;
        private global::Assets.Core.Sync.Controllers.Locations.SyncLocationDecorGenerator _decorGenerator;
        private global::Assets.Core.Sync.Controllers.Locations.HidingZonesController _hidingZonesController;
        private global::Assets.Core.Sync.Views.Scenes.SyncSceneView _syncSceneView;

        // PORTED_RVA: 0x4adc3a8
        public void Init(global::Assets.Core.Manager.GameManager manager, global::LdoeClient.Models.Battle.SyncLocationModel.ISyncLocationModel locationModel, global::Assets.Core.Models.Sync.SyncLocationViewDescription locationViewDescription, global::Assets.Core.Sync.Views.BattleEntitiesViewGenerator battleEntitiesViewGenerator, global::Assets.Core.Sync.Views.Scenes.SyncSceneView syncSceneView)
        {
            _manager = manager;
            _locationModel = locationModel;
            _locationViewDescription = locationViewDescription;
            _battleEntitiesViewGenerator = battleEntitiesViewGenerator;
            _syncSceneView = syncSceneView;
        }

        // PORTED_RVA: 0x4adc41c
        public void Load()
        {
            SyncDecorContext context = new SyncDecorContext(_manager, _locationViewDescription, _battleEntitiesViewGenerator.CharacterGenerationController, LocationContainer);
            _decorGenerator = new SyncLocationDecorGenerator(context);
            if (_manager.SyncGameManager.Models.SyncBattleModels.HidingZoneGridModel.HasHidingZoneGrid)
            {
                _hidingZonesController = new HidingZonesController(_locationModel.HidingZone, _manager.SyncGameManager.Models.SyncBattleModels.HidingZoneGridModel, _manager.LoadManager, LocationContainer.LocationTransform, _locationViewDescription, _syncSceneView.HidingZoneViewManager);
            }
            if (!_manager.SyncGameManager.Models.BattleModel.FieldCurrentBattle.IsApartment)
            {
                CreateChunks();
                GenerateLocation(_locationModel);
                if (_locationModel is ProceduralSyncLocationModel proceduralLocationModel)
                {
                    CreateDecorations(proceduralLocationModel);
                    CreateStaticObstacles(proceduralLocationModel);
                    CreateCombinableObjects(proceduralLocationModel, _battleEntitiesViewGenerator);
                    CreateClientDecorations(proceduralLocationModel);
                }
            }
        }

        // PORTED_RVA: 0x4adca54
        private void CreateChunks()
        {
            _chunks = new LocationControllerChunk[_locationViewDescription.ChunksCountX, _locationViewDescription.ChunksCountZ];
            for (int z = 0; z < _locationViewDescription.ChunksCountZ; z++)
            {
                for (int x = 0; x < _locationViewDescription.ChunksCountX; x++)
                {
                    _chunks[x, z] = new LocationControllerChunk(_locationViewDescription, x, z, LocationContainer.LocationTransform, LocationContainer.ReflectionController);
                }
            }
        }

        // PORTED_RVA: 0x4adcbb8
        private void GenerateLocation(global::LdoeClient.Models.Battle.SyncLocationModel.ISyncLocationModel locationModel)
        {
            _generator = new SyncLocationControllerGenerator();
            _generator.Generate(_manager, _chunks, LocationContainer, locationModel, _locationViewDescription, LocationContainer.LocationTransform);
        }

        // PORTED_RVA: 0x4adcc4c
        private void CreateDecorations(global::LdoeClient.Models.Battle.SyncLocationModel.ProceduralSyncLocationModel proceduralLocationModel)
        {
            _decorationsObject = new GameObject("Decorations");
            _decorationsObject.transform.SetParent(LocationContainer.LocationTransform, false);
            foreach (IClientLocationDecorationPresetGroupItemDescription groupItem in proceduralLocationModel.Decorations)
            {
                foreach (IClientLocationDecorationPresetItemDescription item in groupItem.DecorationPreset.Items)
                {
                    SyncClientLocationDecorationViewDescription viewDescription = _manager.References.SyncClientLocationDecorationViewDescriptions[item.Decoration.Id];
                    UnityEngine.Object prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<UnityEngine.Object>(viewDescription.PrefabAddressables);
                    GameObject go = (GameObject)UnityEngine.Object.Instantiate(prefab, _decorationsObject.transform);
                    go.transform.localPosition = groupItem.Position.ToVector3() + item.Offset.ToVector3();
                }
            }
        }

        // PORTED_RVA: 0x4add680
        private void CreateStaticObstacles(global::LdoeClient.Models.Battle.SyncLocationModel.ProceduralSyncLocationModel proceduralLocationModel)
        {
            _staticObstaclesObject = new GameObject("StaticObstacles");
            _staticObstaclesObject.transform.SetParent(LocationContainer.LocationTransform, false);
            foreach (Tuple<IProceduralLocationStaticObstacleDescription, Vector2D> item in proceduralLocationModel.SmallStaticObstacles)
            {
                CreateStaticObstacle(item.Item1, item.Item2);
            }
            foreach (Tuple<IProceduralLocationStaticObstacleDescription, Vector2D> item in proceduralLocationModel.MediumStaticObstacles)
            {
                CreateStaticObstacle(item.Item1, item.Item2);
            }
            foreach (Tuple<IProceduralLocationStaticObstacleDescription, Vector2D> item in proceduralLocationModel.LargeStaticObstacles)
            {
                CreateStaticObstacle(item.Item1, item.Item2);
            }
        }

        // PORTED_RVA: 0x4ade7d4
        private void CreateStaticObstacle(global::Models.Model.ProceduralLocationStaticObstacle.IProceduralLocationStaticObstacleDescription description, global::Models.Maths.Vector2D position)
        {
            SyncProceduralLocationStaticObstacleViewDescription viewDescription = _manager.References.SyncProceduralLocationStaticObstacleViewDescriptions[description.Id];
            UnityEngine.Object prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<UnityEngine.Object>(viewDescription.PrefabAddressables);
            GameObject go = (GameObject)UnityEngine.Object.Instantiate(prefab, _staticObstaclesObject.transform);
            go.transform.localPosition = position.ToVector3();
            go.transform.localRotation = Quaternion.Euler(viewDescription.Rotation);
        }

        // PORTED_RVA: 0x4adde04
        private void CreateCombinableObjects(global::LdoeClient.Models.Battle.SyncLocationModel.ProceduralSyncLocationModel locationModel, global::Assets.Core.Sync.Views.BattleEntitiesViewGenerator battleEntitiesViewGenerator)
        {
            for (int i = 0; i < locationModel.ZoneACharactersIndexes.Count; i++)
            {
                Tuple<ICharacterDescription, IPositionDescription> item = locationModel.ZoneACharacters[i];
                CreateCombinableObject(battleEntitiesViewGenerator, locationModel.ZoneACharactersIndexes[i].ToString(), item.Item1, item.Item2);
            }
            for (int i = 0; i < locationModel.ZoneBCharactersIndexes.Count; i++)
            {
                Tuple<ICharacterDescription, IPositionDescription> item = locationModel.ZoneBCharacters[i];
                CreateCombinableObject(battleEntitiesViewGenerator, locationModel.ZoneBCharactersIndexes[i].ToString(), item.Item1, item.Item2);
            }
        }

        // PORTED_RVA: 0x4adea28
        private void CreateCombinableObject(global::Assets.Core.Sync.Views.BattleEntitiesViewGenerator battleEntitiesViewGenerator, string entityId, global::Models.Model.CharacterDescription.ICharacterDescription characterDescription, global::Models.Model.Position.IPositionDescription positionDescription)
        {
            SyncCharacterViewDescription viewDescription = _manager.References.SyncCharacterViewDescriptions[characterDescription.Id];
            BaseEntityView entityView;
            switch (viewDescription.CombinableView)
            {
                case "resource":
                    entityView = battleEntitiesViewGenerator.CreateResourceItemView<ResourceItemEntityView>(entityId, characterDescription.Id);
                    break;
                case "fiber":
                    entityView = battleEntitiesViewGenerator.CreateResourceItemView<ResourceFiberEntityView>(entityId, characterDescription.Id);
                    break;
                case "berriesResource":
                    entityView = battleEntitiesViewGenerator.CreateBerriesResourceItemView<ResourceBerriesEntityView>(entityId, characterDescription.Id);
                    break;
                case "woodNode":
                    entityView = battleEntitiesViewGenerator.CreateWoodNodeView<WoodNodeEntityView>(entityId, characterDescription.Id);
                    break;
                case "stoneNode":
                    entityView = battleEntitiesViewGenerator.CreateStoneNodeView<StoneNodeEntityView>(entityId, characterDescription.Id);
                    break;
                default:
                    entityView = null;
                    break;
            }
            if (entityView != null)
            {
                entityView.TransformComponent.UpdatePosition(positionDescription.Position.ToVector3());
                entityView.TransformComponent.SetRotation(positionDescription.Rotation);
            }
        }

        // PORTED_RVA: 0x4ade194
        private void CreateClientDecorations(global::LdoeClient.Models.Battle.SyncLocationModel.ProceduralSyncLocationModel proceduralLocationModel)
        {
            _clientDecorationsObject = new GameObject("ClientDecorations");
            _clientDecorationsObject.transform.SetParent(LocationContainer.LocationTransform, false);
            SyncLocationThemeViewDescription theme = _manager.References.SyncLocationThemeViewDescriptions[_locationViewDescription.GeneratorDecorationsTheme];
            GenerateClientDecorations(_locationViewDescription.LargeDecorationObjectMaxCount, theme.LargeObjects, proceduralLocationModel);
            GenerateClientDecorations(_locationViewDescription.MediumDecorationObjectMaxCount, theme.MediumObjects, proceduralLocationModel);
            GenerateClientDecorations(_locationViewDescription.SmallDecorationObjectMaxCount, theme.SmallObjects, proceduralLocationModel);
            foreach (Tuple<string, Vector2D> item in proceduralLocationModel.ClientDecorations)
            {
                CreateClientDecoration(item.Item1, item.Item2);
            }
        }

        // PORTED_RVA: 0x4adefd4
        private void GenerateClientDecorations(int count, global::System.Collections.Generic.List<string> decorationIds, global::LdoeClient.Models.Battle.SyncLocationModel.ProceduralSyncLocationModel proceduralLocationModel)
        {
            List<Tuple<string, Vector2D>> list = new List<Tuple<string, Vector2D>>();
            foreach (string decorationId in decorationIds)
            {
                SyncLocationThemeDecorationViewDescription viewDescription = _manager.References.SyncLocationThemeDecorationViewDescriptions[decorationId];
                list.Add(new Tuple<string, Vector2D>(decorationId, viewDescription.Size));
            }
            proceduralLocationModel.GenerateClientDecorations(count, list);
        }

        // PORTED_RVA: 0x4adf2c0
        private void CreateClientDecoration(string decorationId, global::Models.Maths.Vector2D position)
        {
            SyncLocationThemeDecorationViewDescription viewDescription = _manager.References.SyncLocationThemeDecorationViewDescriptions[decorationId];
            UnityEngine.Object prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<UnityEngine.Object>(viewDescription.PrefabAddressables);
            GameObject go = (GameObject)UnityEngine.Object.Instantiate(prefab, _clientDecorationsObject.transform);
            go.transform.localPosition = position.ToVector3();
        }

        // PORTED_RVA: 0x4adf430
        public void DebugShowRadiationIndicator()
        {
        }

        // PORTED_RVA: 0x4adf434
        public void DebugHideRadiationIndicator()
        {
        }

        // PORTED_RVA: 0x4adf438
        public override void Dispose()
        {
            _generator?.Dispose();
            _generator = null;
            if (_chunks != null)
            {
                foreach (LocationControllerChunk chunk in _chunks)
                {
                    chunk.Dispose();
                }
                _chunks = null;
            }
            if (_decorationsObject != null)
            {
                UnityEngine.Object.Destroy(_decorationsObject);
                _decorationsObject = null;
            }
            if (_staticObstaclesObject != null)
            {
                UnityEngine.Object.Destroy(_staticObstaclesObject);
                _staticObstaclesObject = null;
            }
            if (_clientDecorationsObject != null)
            {
                UnityEngine.Object.Destroy(_clientDecorationsObject);
                _clientDecorationsObject = null;
            }
            _hidingZonesController = null;
            _decorGenerator?.Dispose();
            _decorGenerator = null;
        }

        // PORTED_RVA: 0x4adf704
        public SyncLocationController()
        {
        }
    }
}
