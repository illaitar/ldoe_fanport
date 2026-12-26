// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapContainer
using Assets.Core.Game.Battle.CameraSystem;
using Assets.Core.Game.GlobalMap.GlobalMapPoint;
using Assets.Core.Game.GlobalMap.PlayerPoint;
using Assets.Core.Game.GlobalMap.Road;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap
{
    public sealed class GlobalMapContainer : MonoBehaviour
    {
        [SerializeField]
        private GlobalMapPlayerContainer _playerPoint;

        [Space]
        [SerializeField]
        private GlobalMapLocationPointsContainer _locationPoints;

        [SerializeField]
        private GlobalMapEventPointsContainer _eventPoints;

        [SerializeField]
        private GlobalMapHordePointsContainer _hordePoints;

        [SerializeField]
        private GlobalMapHordePointsContainer _raidPoints;

        [SerializeField]
        private GlobalMapRepeatablePointsContainer _repeatablePoints;

        [SerializeField]
        private RoadController _roadController;

        [SerializeField]
        private QualitySetterGlobalMap _graphicsController;

        [Space]
        public GlobalMapCanvasController GlobalMapCanvasController;

        // PORTED_RVA: 0x482de30
        public GlobalMapPlayerContainer PlayerPoint => _playerPoint;

        // PORTED_RVA: 0x482de38
        public GlobalMapLocationPointsContainer LocationPoints => _locationPoints;

        // PORTED_RVA: 0x482de40
        public GlobalMapEventPointsContainer EventPoints => _eventPoints;

        // PORTED_RVA: 0x482de48
        public GlobalMapHordePointsContainer HordePoints => _hordePoints;

        // PORTED_RVA: 0x482de50
        public GlobalMapHordePointsContainer RaidPoints => _raidPoints;

        // PORTED_RVA: 0x482de58
        public GlobalMapRepeatablePointsContainer RepeatablePoints => _repeatablePoints;

        // PORTED_RVA: 0x482de60
        public RoadController RoadController => _roadController;

        // PORTED_RVA: 0x482de68
        public QualitySetterGlobalMap GraphicsController => _graphicsController;

        // PORTED_RVA: 0x482de70
        public GlobalMapContainer()
        {
        }
    }
}
