// PORTED_CLASS: Unity.GoogleGroupingApi.DataConverter
namespace Unity.GoogleGroupingApi
{
    public static class DataConverter
    {
        private static string _stringDataTemplate = "{{ \"tags\": [ {{ \"key\":\"{0}\",\"string_value\":\"{1}\" }} ] }}";
        private static string _int64DataTemplate = "{{ \"tags\": [ {{ \"key\":\"{0}\",\"int64_value\":{1} }} ] }}";
        private static string _booleanDataTemplate = "{{ \"tags\": [ {{ \"key\":\"{0}\",\"boolean_value\":{1} }} ] }}";
        private static string _timeDataTemplate = "{{\"tags\": [{{\"key\": \"{0}\",\"time_value\": {{\"seconds\": {1} }} }} ] }}";

        // PORTED_RVA: 0x8c55404
        static DataConverter()
        {
        }

        // PORTED_RVA: 0x8c55228
        public static string GenerateIntTag(string key, long value)
        {
            return string.Format(_int64DataTemplate, key, value);
        }

        // PORTED_RVA: 0x8c552bc
        public static string GenerateBoolTag(string key, bool value)
        {
            return string.Format(_booleanDataTemplate, key, value.ToString().ToLower());
        }

        // PORTED_RVA: 0x8c55370
        public static string GenerateTimeTag(string key, long value)
        {
            return string.Format(_timeDataTemplate, key, value);
        }
    }
}
