// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorObjectController
using Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description;
using Assets.Core.Models.Arguments;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.FairStageConcerto
{
    public class FairStageConcertoLocationDecorObjectController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController
    {
        private global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer _container;
        private global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoDecorViewDescription _viewDescription;
        private global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoPlayerControllerBase _playerController;
        private global::Assets.Core.Models.Arguments.Arguments _args;
        private global::Assets.Core.Models.Users.Player _player;
        private float _elapsedTime;
        private bool _inited;
        private float _playerDistance;
        private global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.MusiciansSpawnerController _musiciansSpawner;
        private int _framesForStartCameraAnimate = 10;

        // PORTED_RVA: 0x4b6b728
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            base.Init(manager, battleController, location, view);
            _viewDescription = (FairStageConcertoDecorViewDescription)View;
            _container = (FairStageConcertoLocationDecorContainer)Container;
            _player = GameManager.Player;
            _args = new Arguments();
            _args.AddEntity("player", GameManager.Player);
            _args.AddEntity("character", GameManager.Player.Character);
            _args.AddEntity("location", BattleController.Location);
            _elapsedTime = _container.UpdateDuration;
            _container.Musicians.Init();
            _musiciansSpawner = new MusiciansSpawnerController(GameManager, BattleController.Location, _viewDescription, _container);
            _musiciansSpawner.Init(BattleController.BattleContext, this);
            SetPlayerController(_musiciansSpawner.BuildPlayerController());
            _inited = true;
        }

        // PORTED_RVA: 0x4b6bcfc
        public void SetPlayerController(global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoPlayerControllerBase playerController)
        {
            DisposePlayerController();
            _playerController = playerController;
            _playerController.Init(_container);
            _playerController.StartPlaying += OnStartPlaying;
            _playerController.StopPlaying += OnStopPlaying;
        }

        // PORTED_RVA: 0x4b6c088
        public void Update()
        {
            if (!_inited)
            {
                return;
            }
            _elapsedTime -= Time.deltaTime;
            if (_elapsedTime > 0f)
            {
                return;
            }
            float updateDuration = _container.UpdateDuration;
            _elapsedTime += updateDuration;
            _playerController.Update(updateDuration);
            _playerDistance = Vector3.Distance(_container.Transform.position, _player.Character.Position);
            _playerController.SetPitch(GetPitch(_playerDistance));
            _musiciansSpawner.Update(_playerDistance);
        }

        // PORTED_RVA: 0x4b6c270
        public void LateUpdate()
        {
            if (!_inited || !_viewDescription.AnimateCamera)
            {
                return;
            }
            if (_framesForStartCameraAnimate > 0)
            {
                _framesForStartCameraAnimate--;
                return;
            }
            _playerController.UpdateCamera(_playerDistance, Time.deltaTime);
        }

        // PORTED_RVA: 0x4b6c2e4
        private void OnStopPlaying()
        {
            _container.Musicians.StopPlaying();
        }

        // PORTED_RVA: 0x4b6c30c
        private void OnStartPlaying(global::Assets.Core.Manager.Audio.ISoundUnit sound)
        {
            _container.Musicians.Play(sound);
        }

        // PORTED_RVA: 0x4b6c200
        private float GetPitch(float playerDistance)
        {
            return _container.PitchCurve.Evaluate(playerDistance);
        }

        // PORTED_RVA: 0x4b6c334
        public override void Dispose()
        {
            base.Dispose();
            if (!_inited)
            {
                return;
            }
            _musiciansSpawner.Dispose();
            DisposePlayerController();
            _container.Musicians.Dispose();
            _inited = false;
        }

        // PORTED_RVA: 0x4b6be18
        private void DisposePlayerController()
        {
            if (_playerController == null)
            {
                return;
            }
            _playerController.StartPlaying -= OnStartPlaying;
            _playerController.StopPlaying -= OnStopPlaying;
            _container.Musicians.StopPlaying();
            _playerController.Dispose();
        }

        // PORTED_RVA: 0x4b6c50c
        public void DebugNextTrack()
        {
            _playerController.NextTrack();
        }

        // PORTED_RVA: 0x4b6c528
        public FairStageConcertoLocationDecorObjectController()
        {
        }
    }
}
