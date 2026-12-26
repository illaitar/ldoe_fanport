// PORTED_CLASS: LdoeClient.Controllers.Controller
namespace LdoeClient.Controllers
{
    public abstract class Controller : IController
    {
        public abstract void Activate();

        public abstract void Deactivate();

        // PORTED_RVA: 0x8a6909c
        protected Controller()
        {
        }
    }
}
