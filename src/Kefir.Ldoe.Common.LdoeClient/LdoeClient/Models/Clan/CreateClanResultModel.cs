// PORTED_CLASS: LdoeClient.Models.Clan.CreateClanResultModel
using System;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Models.Clan
{
    public class CreateClanResultModel : ICreateClanResultModel
    {
        private string _createClanResult;

        // PORTED_RVA: 0x89d2d4c
        // PORTED_RVA: 0x89d2dfc
        public event Action<string> ResultReceived;

        // PORTED_RVA: 0x89d2eac
        public void Update(IValue value)
        {
            _createClanResult = value.AsString();
            ResultReceived?.Invoke(_createClanResult);
        }

        // PORTED_RVA: 0x89d2f88
        public CreateClanResultModel()
        {
        }
    }
}
