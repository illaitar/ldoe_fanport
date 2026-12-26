namespace Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420
{
    public class ErrorData : global::Unity.SB2420Texas.FSM.IErrorData
    {
        public string Header { get; }
        public string Description { get; }
        public string Button { get; }

        public ErrorData(string header, string description, string button)
        {
            Header = header;
            Description = description;
            Button = button;
        }
    }
}
