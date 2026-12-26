// PORTED_CLASS: Framework.Http.Dto.Error.ForwardTokenError
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Error
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
    [JsonDerivedType(typeof(Database), "database")]
    [JsonDerivedType(typeof(Token), "token")]
    public abstract class ForwardTokenError : IEquatable<ForwardTokenError>
    {
        public sealed class Database : ForwardTokenError, IEquatable<Database>
        {
            // PORTED_RVA: 0x88b6538
            protected override Type EqualityContract => typeof(Database);

            // PORTED_RVA: 0x88b6598
            // PORTED_RVA: 0x88b65a0
            [JsonPropertyName("message")]
            [JsonRequired]
            public DatabaseMessage Message { get; set; }

            // PORTED_RVA: 0x88b6528
            public Database(DatabaseMessage Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x88b65a8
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

            // PORTED_RVA: 0x88b6690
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

            // PORTED_RVA: 0x88b6748
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<DatabaseMessage>.Default.GetHashCode(Message);
            }

            // PORTED_RVA: 0x88b67c4
            public override bool Equals(object obj)
            {
                return Equals(obj as Database);
            }

            // PORTED_RVA: 0x88b68c0
            public sealed override bool Equals(ForwardTokenError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88b6828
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

        public sealed class Token : ForwardTokenError, IEquatable<Token>
        {
            // PORTED_RVA: 0x88b68dc
            protected override Type EqualityContract => typeof(Token);

            // PORTED_RVA: 0x88b693c
            // PORTED_RVA: 0x88b6944
            [JsonPropertyName("message")]
            [JsonRequired]
            public TokenMessage Message { get; set; }

            // PORTED_RVA: 0x88b68cc
            public Token(TokenMessage Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x88b694c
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

            // PORTED_RVA: 0x88b6a34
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

            // PORTED_RVA: 0x88b6aec
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<TokenMessage>.Default.GetHashCode(Message);
            }

            // PORTED_RVA: 0x88b6b68
            public override bool Equals(object obj)
            {
                return Equals(obj as Token);
            }

            // PORTED_RVA: 0x88b6c64
            public sealed override bool Equals(ForwardTokenError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88b6bcc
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

        // PORTED_RVA: 0x88b624c
        protected virtual Type EqualityContract => typeof(ForwardTokenError);

        // PORTED_RVA: 0x88b62ac
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("ForwardTokenError");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88b6394
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            return false;
        }

        // PORTED_RVA: 0x88b639c
        public override int GetHashCode()
        {
            return EqualityComparer<Type>.Default.GetHashCode(EqualityContract);
        }

        // PORTED_RVA: 0x88b6410
        public override bool Equals(object obj)
        {
            return Equals(obj as ForwardTokenError);
        }

        // PORTED_RVA: 0x88b6498
        public virtual bool Equals(ForwardTokenError other)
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

        // PORTED_RVA: 0x88b6520
        protected ForwardTokenError()
        {
        }
    }
}
