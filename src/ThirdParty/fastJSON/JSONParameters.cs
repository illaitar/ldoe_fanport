// PORTED_CLASS: fastJSON.JSONParameters
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace fastJSON
{
    public sealed class JSONParameters
    {
        public bool UseOptimizedDatasetSchema = true;
        public bool UseFastGuid = true;
        public bool SerializeNullValues = true;
        public bool UseUTCDateTime = true;
        public bool ShowReadOnlyProperties;
        public bool UsingGlobalTypes = true;
        public bool IgnoreCaseOnDeserialize;
        public bool EnableAnonymousTypes;
        public bool UseExtensions = true;
        public bool UseEscapedUnicode = true;
        public bool KVStyleStringDictionary;
        public bool UseValuesOfEnums;
        public List<Type> IgnoreAttributes = new List<Type> { typeof(XmlIgnoreAttribute), typeof(NonSerializedAttribute) };
        public bool ParametricConstructorOverride;
        public bool DateTimeMilliseconds;
        public byte SerializerMaxDepth = 20;
        public bool InlineCircularReferences;
        public bool SerializeToLowerCaseNames;
        public bool AddUnderBeforeUpperCaseSymbols;

        // PORTED_RVA: 0x9582030
        public void FixValues()
        {
            if (UseExtensions == false)
            {
                UsingGlobalTypes = false;
                InlineCircularReferences = true;
            }

            if (EnableAnonymousTypes)
            {
                ShowReadOnlyProperties = true;
            }
        }

        // PORTED_RVA: 0x9582058
        public JSONParameters()
        {
        }
    }
}
