// PORTED_CLASS: Framework.Http.Protocol.ProtocolError`1
using System;
using System.Collections.Generic;
using System.Text;

namespace Framework.Http.Protocol
{
    public abstract class ProtocolError<T> : IEquatable<ProtocolError<T>>
    {
        public sealed class NoResponse : ProtocolError<T>, IEquatable<NoResponse>
        {
            // PORTED_RVA: 0x75bd74c
            protected override Type EqualityContract => typeof(NoResponse);

            // PORTED_RVA: 0x75bd784
            public string Message { get; }

            // PORTED_RVA: 0x75bd718
            public NoResponse(string Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x75bd78c
            public override string ToString()
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("NoResponse");
                stringBuilder.Append(" { ");
                if (PrintMembers(stringBuilder))
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append('}');
                return stringBuilder.ToString();
            }

            // PORTED_RVA: 0x75bd878
            protected override bool PrintMembers(StringBuilder builder)
            {
                if (base.PrintMembers(builder))
                {
                    builder.Append(", ");
                }
                builder.Append("Message = ");
                builder.Append(Message);
                return true;
            }

            // PORTED_RVA: 0x75bd940
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Message);
            }

            // PORTED_RVA: 0x75bd9d0
            public override bool Equals(object obj)
            {
                return Equals(obj as NoResponse);
            }

            // PORTED_RVA: 0x75bda3c
            public sealed override bool Equals(ProtocolError<T> other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x75bda54
            public bool Equals(NoResponse other)
            {
                if ((object)this != other)
                {
                    if (base.Equals(other))
                    {
                        return EqualityComparer<string>.Default.Equals(Message, other.Message);
                    }
                    return false;
                }
                return true;
            }
        }

        public sealed class UnexpectedStatus : ProtocolError<T>, IEquatable<UnexpectedStatus>
        {
            // PORTED_RVA: 0x7cb67a4
            protected override Type EqualityContract => typeof(UnexpectedStatus);

            // PORTED_RVA: 0x7cb67dc
            public int StatusCode { get; }

            // PORTED_RVA: 0x7cb67e4
            public string Content { get; }

            // PORTED_RVA: 0x7cb6768
            public UnexpectedStatus(int StatusCode, string Content)
            {
                this.StatusCode = StatusCode;
                this.Content = Content;
            }

            // PORTED_RVA: 0x7cb67ec
            public override string ToString()
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("UnexpectedStatus");
                stringBuilder.Append(" { ");
                if (PrintMembers(stringBuilder))
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append('}');
                return stringBuilder.ToString();
            }

            // PORTED_RVA: 0x7cb68d8
            protected override bool PrintMembers(StringBuilder builder)
            {
                if (base.PrintMembers(builder))
                {
                    builder.Append(", ");
                }
                builder.Append("StatusCode = ");
                builder.Append(StatusCode.ToString());
                builder.Append(", Content = ");
                builder.Append(Content);
                return true;
            }

            // PORTED_RVA: 0x7cb69ec
            public override int GetHashCode()
            {
                return (base.GetHashCode() * -1521134295 + EqualityComparer<int>.Default.GetHashCode(StatusCode)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Content);
            }

            // PORTED_RVA: 0x7cb6ab8
            public override bool Equals(object obj)
            {
                return Equals(obj as UnexpectedStatus);
            }

            // PORTED_RVA: 0x7cb6b24
            public sealed override bool Equals(ProtocolError<T> other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x7cb6b3c
            public bool Equals(UnexpectedStatus other)
            {
                if ((object)this != other)
                {
                    if (base.Equals(other) && EqualityComparer<int>.Default.Equals(StatusCode, other.StatusCode))
                    {
                        return EqualityComparer<string>.Default.Equals(Content, other.Content);
                    }
                    return false;
                }
                return true;
            }
        }

        public sealed class InvalidFormat : ProtocolError<T>, IEquatable<InvalidFormat>
        {
            // PORTED_RVA: 0x6de261c
            protected override Type EqualityContract => typeof(InvalidFormat);

            // PORTED_RVA: 0x6de2654
            public int StatusCode { get; }

            // PORTED_RVA: 0x6de265c
            public string Content { get; }

            // PORTED_RVA: 0x6de25e0
            public InvalidFormat(int StatusCode, string Content)
            {
                this.StatusCode = StatusCode;
                this.Content = Content;
            }

            // PORTED_RVA: 0x6de2664
            public override string ToString()
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("InvalidFormat");
                stringBuilder.Append(" { ");
                if (PrintMembers(stringBuilder))
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append('}');
                return stringBuilder.ToString();
            }

            // PORTED_RVA: 0x6de2750
            protected override bool PrintMembers(StringBuilder builder)
            {
                if (base.PrintMembers(builder))
                {
                    builder.Append(", ");
                }
                builder.Append("StatusCode = ");
                builder.Append(StatusCode.ToString());
                builder.Append(", Content = ");
                builder.Append(Content);
                return true;
            }

            // PORTED_RVA: 0x6de2864
            public override int GetHashCode()
            {
                return (base.GetHashCode() * -1521134295 + EqualityComparer<int>.Default.GetHashCode(StatusCode)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Content);
            }

            // PORTED_RVA: 0x6de2930
            public override bool Equals(object obj)
            {
                return Equals(obj as InvalidFormat);
            }

            // PORTED_RVA: 0x6de299c
            public sealed override bool Equals(ProtocolError<T> other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x6de29b4
            public bool Equals(InvalidFormat other)
            {
                if ((object)this != other)
                {
                    if (base.Equals(other) && EqualityComparer<int>.Default.Equals(StatusCode, other.StatusCode))
                    {
                        return EqualityComparer<string>.Default.Equals(Content, other.Content);
                    }
                    return false;
                }
                return true;
            }
        }

        public sealed class Rejected : ProtocolError<T>, IEquatable<Rejected>
        {
            // PORTED_RVA: 0x7a427b0
            protected override Type EqualityContract => typeof(Rejected);

            // PORTED_RVA: 0x7a427e8
            public T Error { get; }

            // PORTED_RVA: 0x7a4277c
            public Rejected(T Error)
            {
                this.Error = Error;
            }

            // PORTED_RVA: 0x7a427f0
            public override string ToString()
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("Rejected");
                stringBuilder.Append(" { ");
                if (PrintMembers(stringBuilder))
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append('}');
                return stringBuilder.ToString();
            }

            // PORTED_RVA: 0x7a428dc
            protected override bool PrintMembers(StringBuilder builder)
            {
                if (base.PrintMembers(builder))
                {
                    builder.Append(", ");
                }
                builder.Append("Error = ");
                builder.Append(Error);
                return true;
            }

            // PORTED_RVA: 0x7a429a4
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<T>.Default.GetHashCode(Error);
            }

            // PORTED_RVA: 0x7a42a10
            public override bool Equals(object obj)
            {
                return Equals(obj as Rejected);
            }

            // PORTED_RVA: 0x7a42a7c
            public sealed override bool Equals(ProtocolError<T> other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x7a42a94
            public bool Equals(Rejected other)
            {
                if ((object)this != other)
                {
                    if (base.Equals(other))
                    {
                        return EqualityComparer<T>.Default.Equals(Error, other.Error);
                    }
                    return false;
                }
                return true;
            }
        }

        // PORTED_RVA: 0x77dcfac
        protected virtual Type EqualityContract => typeof(ProtocolError<T>);

        // PORTED_RVA: 0x77dcfe4
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("ProtocolError");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x77dd0cc
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            return false;
        }

        // PORTED_RVA: 0x77dd0d4
        public override int GetHashCode()
        {
            return EqualityComparer<Type>.Default.GetHashCode(EqualityContract);
        }

        // PORTED_RVA: 0x77dd148
        public override bool Equals(object obj)
        {
            return Equals(obj as ProtocolError<T>);
        }

        // PORTED_RVA: 0x77dd1c8
        public virtual bool Equals(ProtocolError<T> other)
        {
            if ((object)this != other)
            {
                if ((object)other != null)
                {
                    return EqualityContract == other.EqualityContract;
                }
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x77dd250
        protected ProtocolError()
        {
        }
    }
}
