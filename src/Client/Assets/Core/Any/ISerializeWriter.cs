// PORTED_CLASS: Assets.Core.Any.ISerializeWriter
namespace Assets.Core.Any
{
    public interface ISerializeWriter
    {
        void WriteKey(string key);
        void WriteArrayStart();
        void WriteArrayEnd();
        void NextValue();
        void WriteDictionaryStart();
        void WriteDictionaryEnd();
        void WriteKeyValue(string key, global::Assets.Core.Models.SerializableModels.ISerializableObject value);
        void WriteValue(global::Assets.Core.Models.SerializableModels.ISerializableObject value);
        void WriteKeyValue(string key, int value);
        void WriteValue(char[] value);
        void WriteValue(char value);
        void WriteValue(int value);
        void WriteKeyValue(string key, long value);
        void WriteValue(long value);
        void WriteKeyValue(string key, float value);
        void WriteValue(float value);
        void WriteKeyValue(string key, double value);
        void WriteValue(double value);
        void WriteKeyValue(string key, string value);
        void WriteValue(string value);
        void WriteKeyValue(string key, bool value);
        void WriteValue(bool value);
        void WriteKeyValue(string key, global::UnityEngine.Vector3 value);
        void WriteValue(global::UnityEngine.Vector3 value);
        void WriteKeyValue(string key, global::Extensions.IntPrivate value);
        void WriteValue(global::Extensions.IntPrivate value);
        void WriteKeyValue(string key, global::Extensions.DoublePrivate value);
        void WriteValue(global::Extensions.DoublePrivate value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IEnumerable<int> value);
        void WriteValue(global::System.Collections.Generic.IEnumerable<int> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IEnumerable<char[]> value);
        void WriteValue(global::System.Collections.Generic.IEnumerable<char[]> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IEnumerable<global::Extensions.IntPrivate> value);
        void WriteValue(global::System.Collections.Generic.IEnumerable<global::Extensions.IntPrivate> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IEnumerable<global::Extensions.DoublePrivate> value);
        void WriteValue(global::System.Collections.Generic.IEnumerable<global::Extensions.DoublePrivate> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IEnumerable<string> value);
        void WriteValue(global::System.Collections.Generic.IEnumerable<string> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IEnumerable<float> value);
        void WriteValue(global::System.Collections.Generic.IEnumerable<float> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IEnumerable<double> value);
        void WriteValue(global::System.Collections.Generic.IEnumerable<double> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IDictionary<string, string> value);
        void WriteValue(global::System.Collections.Generic.IDictionary<string, string> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IDictionary<string, int> value);
        void WriteValue(global::System.Collections.Generic.IDictionary<string, int> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IDictionary<string, long> value);
        void WriteValue(global::System.Collections.Generic.IDictionary<string, long> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Vector3> value);
        void WriteValue(global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Vector3> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IDictionary<string, bool> value);
        void WriteValue(global::System.Collections.Generic.IDictionary<string, bool> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IDictionary<string, global::Extensions.DoublePrivate> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.IList<string>> values);
        void WriteValue(global::System.Collections.Generic.IDictionary<string, global::Extensions.DoublePrivate> value);
        void WriteValue(global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.IList<string>> values);
        void WriteKeyValue<T>(string key, T value) where T : global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.SerializableModels.ISerializableObject>, global::System.Collections.ICollection;
        void WriteValue(global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.SerializableModels.ISerializableObject> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IDictionary<string, global::Extensions.IntPrivate> value);
        void WriteValue(global::System.Collections.Generic.IDictionary<string, global::Extensions.IntPrivate> value);
        void WriteKeyValue(string key, global::System.Collections.Generic.IDictionary<string, double> value);
        void WriteValue(global::System.Collections.Generic.IDictionary<string, double> value);
        void WriteKeyListValue(string key, global::System.Collections.Generic.IList<object> value);
        void WriteValue(global::System.Collections.Generic.IList<object> value);
        void WriteValue(global::System.Collections.Generic.IDictionary<string, object> value);
        void WriteKeyValue(string key, char[] value);
        void WriteKeyValue(string key, object value);
        void WriteValue(object value);
        string GetString();
    }
}
