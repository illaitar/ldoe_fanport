// PORTED_CLASS: LdoeClient.Controllers.Battle.ClientDebugger.IBinaryEntitiesLogModel
using System;

namespace LdoeClient.Controllers.Battle.ClientDebugger
{
    public interface IBinaryEntitiesLogModel
    {
        bool IsParseEnabled { get; }
        void AddPlayerLog(string playerLog, bool isWhole);
        void AddEntityLog(string entityId, string log, bool isWhole);
        void Print(string serverStr, bool isWhole, DateTime dateTime, int frameCount);
    }
}
