// PORTED_CLASS: LdoeClient.Senders.ContractsSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Contracts;

namespace LdoeClient.Senders
{
    public class ContractsSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8925780
        public ContractsSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x89257b0
        public void SendContractAccept(string contract, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new StartContractMessage(contract), callbacks);
        }

        // PORTED_RVA: 0x8925898
        public void SendContractCancel(string contract, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new CancelContractMessage(contract), callbacks);
        }

        // PORTED_RVA: 0x8925980
        public void SendContractFinish(string contract, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new FinishContractMessage(contract), callbacks);
        }
    }
}
