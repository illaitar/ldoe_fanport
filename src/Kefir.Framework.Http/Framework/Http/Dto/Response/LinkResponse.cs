// PORTED_CLASS: Framework.Http.Dto.Response.LinkResponse
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response
{
    public class LinkResponse : IEquatable<LinkResponse>
    {
        // PORTED_RVA: 0x88b50ec
        protected virtual Type EqualityContract => typeof(LinkResponse);

        // PORTED_RVA: 0x88b514c
        // PORTED_RVA: 0x88b5154
        [JsonPropertyName("kefir_id")]
        [JsonRequired]
        public string KefirId { get; set; }

        // PORTED_RVA: 0x88b50cc
        public LinkResponse(string KefirId)
        {
            this.KefirId = KefirId;
        }

        // PORTED_RVA: 0x88b515c
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("LinkResponse");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88b5244
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            builder.Append("KefirId = ");
            builder.Append(KefirId);
            return true;
        }

        // PORTED_RVA: 0x88b52bc
        public override int GetHashCode()
        {
            return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(KefirId);
        }

        // PORTED_RVA: 0x88b5378
        public override bool Equals(object obj)
        {
            return Equals(obj as LinkResponse);
        }

        // PORTED_RVA: 0x88b5400
        public virtual bool Equals(LinkResponse other)
        {
            if ((object)this != other)
            {
                if ((object)other != null && EqualityContract == other.EqualityContract)
                {
                    return EqualityComparer<string>.Default.Equals(KefirId, other.KefirId);
                }
                return false;
            }
            return true;
        }
    }
}
