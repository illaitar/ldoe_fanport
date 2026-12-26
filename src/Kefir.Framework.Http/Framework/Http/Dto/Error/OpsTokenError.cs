// PORTED_CLASS: Framework.Http.Dto.Error.OpsTokenError
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Error
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
    [JsonDerivedType(typeof(Database), "database")]
    [JsonDerivedType(typeof(Token), "token")]
    public abstract class OpsTokenError : IEquatable<OpsTokenError>
    {
        public sealed class Database : OpsTokenError, IEquatable<Database>
        {
            // PORTED_RVA: 0x88bac18
            protected override Type EqualityContract => typeof(Database);

            // PORTED_RVA: 0x88bac78
            // PORTED_RVA: 0x88bac80
            [JsonPropertyName("message")]
            [JsonRequired]
            public DatabaseMessage Message { get; set; }

            // PORTED_RVA: 0x88bac08
            public Database(DatabaseMessage Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x88bac88
            public override string ToString()
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("Database");
                stringBuilder.Append(" { ");
                if (PrintMembers(stringBuilder))
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append('}');
                return stringBuilder.ToString();
            }

            // PORTED_RVA: 0x88bad70
            protected override bool PrintMembers(StringBuilder builder)
            {
                if (base.PrintMembers(builder))
                {
                    builder.Append(", ");
                }
                builder.Append("Message = ");
                builder.Append(Message.ToString());
                return true;
            }

            // PORTED_RVA: 0x88bae28
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<DatabaseMessage>.Default.GetHashCode(Message);
            }

            // PORTED_RVA: 0x88baea4
            public override bool Equals(object obj)
            {
                return Equals(obj as Database);
            }

            // PORTED_RVA: 0x88bafa0
            public sealed override bool Equals(OpsTokenError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88baf08
            public bool Equals(Database other)
            {
                if ((object)this != other)
                {
                    if (base.Equals(other))
                    {
                        return EqualityComparer<DatabaseMessage>.Default.Equals(Message, other.Message);
                    }
                    return false;
                }
                return true;
            }
        }

        public sealed class Token : OpsTokenError, IEquatable<Token>
        {
            // PORTED_RVA: 0x88bafbc
            protected override Type EqualityContract => typeof(Token);

            // PORTED_RVA: 0x88bb01c
            // PORTED_RVA: 0x88bb024
            [JsonPropertyName("message")]
            [JsonRequired]
            public TokenMessage Message { get; set; }

            // PORTED_RVA: 0x88bafac
            public Token(TokenMessage Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x88bb02c
            public override string ToString()
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("Token");
                stringBuilder.Append(" { ");
                if (PrintMembers(stringBuilder))
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append('}');
                return stringBuilder.ToString();
            }

            // PORTED_RVA: 0x88bb114
            protected override bool PrintMembers(StringBuilder builder)
            {
                if (base.PrintMembers(builder))
                {
                    builder.Append(", ");
                }
                builder.Append("Message = ");
                builder.Append(Message.ToString());
                return true;
            }

            // PORTED_RVA: 0x88bb1cc
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<TokenMessage>.Default.GetHashCode(Message);
            }

            // PORTED_RVA: 0x88bb248
            public override bool Equals(object obj)
            {
                return Equals(obj as Token);
            }

            // PORTED_RVA: 0x88bb344
            public sealed override bool Equals(OpsTokenError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88bb2ac
            public bool Equals(Token other)
            {
                if ((object)this != other)
                {
                    if (base.Equals(other))
                    {
                        return EqualityComparer<TokenMessage>.Default.Equals(Message, other.Message);
                    }
                    return false;
                }
                return true;
            }
        }

        [JsonConverter(typeof(JsonStringEnumConverter<DatabaseMessage>))]
        public enum DatabaseMessage
        {
            UserNotFound = 0,
            Pool = 1,
            Other = 2,
        }

        [JsonConverter(typeof(JsonStringEnumConverter<TokenMessage>))]
        public enum TokenMessage
        {
            GenerationDisabled = 0,
            GenerationFailed = 1,
        }

        // PORTED_RVA: 0x88ba92c
        protected virtual Type EqualityContract => typeof(OpsTokenError);

        // PORTED_RVA: 0x88ba98c
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("OpsTokenError");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88baa74
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            return false;
        }

        // PORTED_RVA: 0x88baa7c
        public override int GetHashCode()
        {
            return EqualityComparer<Type>.Default.GetHashCode(EqualityContract);
        }

        // PORTED_RVA: 0x88baaf0
        public override bool Equals(object obj)
        {
            return Equals(obj as OpsTokenError);
        }

        // PORTED_RVA: 0x88bab78
        public virtual bool Equals(OpsTokenError other)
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

        // PORTED_RVA: 0x88bac00
        protected OpsTokenError()
        {
        }
    }
}
