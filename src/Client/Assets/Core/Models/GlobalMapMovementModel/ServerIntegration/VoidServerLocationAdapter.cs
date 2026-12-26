// PORTED_CLASS: Assets.Core.Models.GlobalMapMovementModel.ServerIntegration.VoidServerLocationAdapter
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.GlobalMapMovementModel.ServerIntegration
{
    public class VoidServerLocationAdapter : IServerLocationAdapter
    {
        private readonly IEither<string, Unit> _result;

        // PORTED_RVA: 0x5dd21b4
        public static IServerLocationAdapter Instance { get; } = new VoidServerLocationAdapter();

        // PORTED_RVA: 0x5dd220c
        private VoidServerLocationAdapter()
        {
            _result = new Right<string, Unit>(Unit.unit);
        }

        // PORTED_RVA: 0x5dd22a8
        public async IAwaiter<IEither<string, Unit>> EnterLocation(RequestManager requestManager)
        {
            return _result;
        }
    }
}
