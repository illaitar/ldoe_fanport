// PORTED_CLASS: Client.Auth.KefirId.Browser.SignInStateVerdict
namespace Client.Auth.KefirId.Browser
{
    public enum SignInStateVerdict
    {
        Valid = 0,
        Malformed = 1,
        ForeignDevice = 2,
        Expired = 3,
        AlreadyUsed = 4,
    }
}
