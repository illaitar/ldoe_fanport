// PORTED_CLASS: Client.Auth.Session.Steps.SessionStepStatus
namespace Client.Auth.Session.Steps
{
    public enum SessionStepStatus
    {
        None = 0,
        InProgress = 1,
        Succeeded = 2,
        FailedRecoverable = 3,
        FailedTerminal = 4,
    }
}
