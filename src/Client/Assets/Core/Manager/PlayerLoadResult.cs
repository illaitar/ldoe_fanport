using System.Collections.Generic;

namespace Assets.Core.Manager
{
    public sealed class PlayerLoadResult
    {
        public IDictionary<string, object> MigratedSave { get; }
        public IDictionary<string, object> ServerResponse { get; }

        public PlayerLoadResult(IDictionary<string, object> migratedSave, IDictionary<string, object> serverResponse)
        {
            MigratedSave = migratedSave;
            ServerResponse = serverResponse;
        }
    }
}
