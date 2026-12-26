using System;
using UnityEngine;

namespace Assets.Core.Manager.GameLoop
{
    public class GameLoop
    {
        private readonly GameManager _manager;
        private readonly GameManagerContext _context;

        public GameLoop(GameManager manager, GameManagerContext context)
        {
            _manager = manager;
            _context = context;
        }

        public void Update()
        {
            _manager.GameSessionManager.Update();
            _manager.RequestManager.Update();
            _manager.CryptoManager.Update();
            _manager.PlayersManager.Update();
            _manager.LocationsManager.Update();
            _manager.TransactionManager.Update();
            _context.SyncGameManager?.MonoUpdate();
            _manager.PaymentsManagerSupervisor.Update();

            if (!_manager.LoadCompleted)
            {
                return;
            }
            if (!_manager.RequestManager.NetworkStatusController.IsActiveConnection)
            {
                return;
            }
            if (_manager.BanController.IsBanned)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            _manager.ProducerService.Tick(deltaTime);
            double before = _context.TsNow.Now;
            _context.TsNow.Update(deltaTime);
            if (_context.Engine != null)
            {
                double after = _context.TsNow.Now;
                _context.Engine.Update(Math.Min(after - before, deltaTime));
            }
        }
    }
}
