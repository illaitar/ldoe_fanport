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

        // LDOE_PATCH: expose UpdateTicks publicly for RuntimePerfBench in Ldoe.Runtime.asmdef
        public static long UpdateTicks;

        public void Update()
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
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
                UpdateTicks += System.Diagnostics.Stopwatch.GetTimestamp() - t0;
                return;
            }
            // DISABLED_SCOPE: offline mode runs local simulation without live BTL server socket
            if (_manager.BanController.IsBanned)
            {
                UpdateTicks += System.Diagnostics.Stopwatch.GetTimestamp() - t0;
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
            UpdateTicks += System.Diagnostics.Stopwatch.GetTimestamp() - t0;
        }
    }
}
