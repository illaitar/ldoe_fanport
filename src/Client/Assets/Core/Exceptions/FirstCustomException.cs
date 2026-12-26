// PORTED_CLASS: Assets.Core.Exceptions.FirstCustomException
namespace Assets.Core.Exceptions
{
    public sealed class FirstCustomException : global::System.SystemException
    {
        private readonly string _source;

        // PORTED_RVA: 0x5b621cc
        public override string StackTrace { get; }

        // PORTED_RVA: 0x5b621d4
        public override string Message { get; }

        // PORTED_RVA: 0x5b621dc
        public override string Source
        {
            get => _source;
            set { }
        }

        // PORTED_RVA: 0x5b621e8
        public FirstCustomException(string message, string stackTrace)
            : this("First", message, stackTrace)
        {
        }

        // PORTED_RVA: 0x5b62248
        public FirstCustomException(string prefix, string message, string stackTrace)
            : base(message, null)
        {
            StackTrace = string.Format("at {0}.{1}.{2}", prefix, stackTrace.GetHashCode(), ModifyStackTrace(stackTrace));
            Message = message;
            _source = string.Empty;
        }

        // PORTED_RVA: 0x5b623bc
        public static string StackTraceOf(global::System.Exception exception)
        {
            global::System.Text.StringBuilder sb = new global::System.Text.StringBuilder();
            global::System.Collections.Generic.Stack<global::System.Exception> stack = new global::System.Collections.Generic.Stack<global::System.Exception>();
            stack.Push(exception);
            while (stack.Count > 0)
            {
                global::System.Exception current = stack.Pop();
                if (current != null)
                {
                    sb.Append(current.GetType().FullName).Append('\n').Append(current.StackTrace).Append('\n');
                    if (current is global::System.AggregateException aggregateException)
                    {
                        global::System.Collections.ObjectModel.ReadOnlyCollection<global::System.Exception> innerExceptions = aggregateException.Flatten().InnerExceptions;
                        for (int i = innerExceptions.Count - 1; i >= 0; i--)
                        {
                            stack.Push(innerExceptions[i]);
                        }
                    }
                    else
                    {
                        stack.Push(current.InnerException);
                    }
                }
            }

            if (sb.Length <= 0)
            {
                return new global::System.Diagnostics.StackTrace().ToString();
            }

            return sb.ToString();
        }

        // PORTED_RVA: 0x5b62354
        private static string ModifyStackTrace(string stackTrace)
        {
            if (stackTrace.Length < 5)
            {
                return stackTrace;
            }

            int spaceIndex = stackTrace.Substring(0, 5).IndexOf(' ');
            if (spaceIndex < 0)
            {
                return stackTrace;
            }

            return stackTrace.Remove(0, spaceIndex);
        }
    }
}
