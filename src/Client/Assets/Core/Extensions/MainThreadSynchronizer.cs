// PORTED_CLASS: Assets.Core.Extensions.MainThreadSynchronizer
namespace Assets.Core.Extensions
{
    public class MainThreadSynchronizer
    {
        private static global::Framework.Legacy.Core.Awaiter.Awaiter<global::Models.Unit.Unit> _awaiter = new global::Framework.Legacy.Core.Awaiter.Awaiter<global::Models.Unit.Unit>();
        private static int _mainThreadId;

        // PORTED_RVA: 0x5b5b06c
        public static global::Assets.Core.Extensions.MainThreadSynchronizer Instance { get; private set; }

        // PORTED_RVA: 0x5b595d4
        public static bool IsMainThread
        {
            get => global::System.Threading.Thread.CurrentThread.ManagedThreadId == _mainThreadId;
        }

        // PORTED_RVA: 0x5b5b12c
        private MainThreadSynchronizer()
        {
            _mainThreadId = global::System.Threading.Thread.CurrentThread.ManagedThreadId;
        }

        // PORTED_RVA: 0x5b5b1b4
        public static void Init()
        {
            _awaiter = new global::Framework.Legacy.Core.Awaiter.Awaiter<global::Models.Unit.Unit>();
            Instance = new global::Assets.Core.Extensions.MainThreadSynchronizer();
        }

        // PORTED_RVA: 0x5b5b2b0
        public static void CompleteInMainThread()
        {
            global::Framework.Legacy.Core.Awaiter.Awaiter<global::Models.Unit.Unit> awaiter = _awaiter;
            _awaiter = new global::Framework.Legacy.Core.Awaiter.Awaiter<global::Models.Unit.Unit>();
            awaiter.Complete(global::Models.Unit.Unit.unit);
        }

        // PORTED_RVA: 0x5b5b390
        public static global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> WaitForMainThread()
        {
            return _awaiter;
        }

        // PORTED_RVA: 0x5b5b3e8
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
            _awaiter = new global::Framework.Legacy.Core.Awaiter.Awaiter<global::Models.Unit.Unit>();
            _mainThreadId = global::System.Threading.Thread.CurrentThread.ManagedThreadId;
        }
    }
}
