// PORTED_CLASS: Assets.Core.Manager.FluentAnalyticsJsonFormatter
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Any;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;

namespace Assets.Core.Manager
{
    public class FluentAnalyticsJsonFormatter
    {
        private readonly CustomStringBuilder _stringBuilder;
        private readonly JsonWriter _writer;

        // PORTED_RVA: 0x5785994
        public FluentAnalyticsJsonFormatter()
        {
            _stringBuilder = new CustomStringBuilder(new char[500]);
            _writer = new JsonWriter(_stringBuilder);
        }

        // PORTED_RVA: 0x5785aa8
        public void GenerateJsonAsByteArray(Dictionary<string, object> data, ref byte[] bytes)
        {
            CustomStringBuilder builder = BuildJson(data);
            CollectionExtension.Clear(bytes);
            ResizeIfNeeded(ref bytes, builder.GetLength());
            builder.GetBytes(ref bytes);
        }

        // PORTED_RVA: 0x5786840
        private void ResizeIfNeeded(ref byte[] bytes, int minCapacity)
        {
            if (minCapacity <= bytes.Length)
            {
                return;
            }

            int newSize = Math.Max(bytes.Length * 2, minCapacity);
            Array.Resize(ref bytes, newSize);
        }

        // PORTED_RVA: 0x57864f8
        private CustomStringBuilder BuildJson(Dictionary<string, object> data)
        {
            _stringBuilder.Clear();
            _writer.WriteArrayStart();
            _writer.WriteDictionaryStart();
            bool isNotFirst = false;
            foreach (KeyValuePair<string, object> pair in data)
            {
                if (pair.Value == null)
                {
                    CrashlyticsManager.LogException(new FirstCustomException(
                        string.Empty,
                        "FluentAnalyticsJsonFormatter '" + pair.Key + "' item is null",
                        new StackTrace().ToString()));
                }

                if (isNotFirst)
                {
                    _writer.NextValue();
                }

                isNotFirst = true;
                _writer.WriteKeyValue(pair.Key, pair.Value ?? "null");
            }

            _writer.WriteDictionaryEnd();
            _writer.WriteArrayEnd();
            return _stringBuilder;
        }
    }
}
