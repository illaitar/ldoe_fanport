// PORTED_CLASS: Client.Auth.Service.TokenSource
namespace Client.Auth.Service
{
    public enum TokenSource
    {
        None = 0,
        Store = 1,
        Guest = 2,
        KefirId = 3,
        LegacyPair = 4,
    }
}
