// PORTED_CLASS: Client.Models.References.ReferencesProfiler
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace Client.Models.References
{
    public static class ReferencesProfiler
    {
        private sealed class Bucket
        {
            public double Milliseconds;
            public double ParseMilliseconds;
            public double ReadMilliseconds;
            public int Reads;
            public int Hits;
            public long Bytes;
            public string Stage;

            // PORTED_RVA: 0x4b3fa90
            public Bucket()
            {
            }
        }

        private const int TopEntriesInConsole = 25;
        private static readonly object _lock;
        private static readonly Dictionary<string, Bucket> _categories;
        private static readonly List<string> _categoryOrder;
        private static readonly Dictionary<string, Bucket> _files;
        private static readonly List<string> _fileOrder;
        private static readonly Dictionary<string, Bucket> _stages;
        private static readonly List<string> _stageOrder;
        private static readonly Dictionary<string, Bucket> _parseByStage;
        private static readonly List<string> _notes;
        private static readonly char[] _pathSeparators;
        private static bool _running;
        private static string _title;
        private static long _sessionStart;
        private static string _currentStage;
        private static long _stageStart;
        private static string _currentCategory;
        private static long _categoryStart;
        private static double _currentCategoryParseMilliseconds;

        // PORTED_RVA: 0x4b3fa98
        static ReferencesProfiler()
        {
            _lock = new object();
            _categories = new Dictionary<string, Bucket>();
            _categoryOrder = new List<string>();
            _files = new Dictionary<string, Bucket>();
            _fileOrder = new List<string>();
            _stages = new Dictionary<string, Bucket>();
            _stageOrder = new List<string>();
            _parseByStage = new Dictionary<string, Bucket>();
            _notes = new List<string>();
            _pathSeparators = new char[] { '/', '\\' };
            Enabled = true;
        }

        // PORTED_RVA: 0x4b3d0ac
        // PORTED_RVA: 0x4b3d104
        public static bool Enabled { get; set; }

        // PORTED_RVA: 0x4b3d164
        [Conditional("UNITY_EDITOR")]
        public static void Begin(string title)
        {
            lock (_lock)
            {
                Reset();
                if (Enabled)
                {
                    _title = title;
                    _running = true;
                    _sessionStart = Stopwatch.GetTimestamp();
                }
            }
        }

        // PORTED_RVA: 0x4b3d50c
        [Conditional("UNITY_EDITOR")]
        public static void BeginStage(string stage)
        {
            lock (_lock)
            {
                if (_running)
                {
                    CloseCategory();
                    CloseStage();
                    _currentStage = stage;
                    _stageStart = Stopwatch.GetTimestamp();
                }
            }
        }

        // PORTED_RVA: 0x4b3d8a0
        [Conditional("UNITY_EDITOR")]
        public static void EndStage()
        {
            lock (_lock)
            {
                if (_running)
                {
                    CloseCategory();
                    CloseStage();
                }
            }
        }

        // PORTED_RVA: 0x4b3d9d0
        [Conditional("UNITY_EDITOR")]
        public static void MarkCategory(string categoryKey)
        {
            lock (_lock)
            {
                if (_running)
                {
                    CloseCategory();
                    _currentCategory = categoryKey;
                    _categoryStart = Stopwatch.GetTimestamp();
                }
            }
        }

        // PORTED_RVA: 0x4b3db5c
        [Conditional("UNITY_EDITOR")]
        public static void RecordRead(string filePath, double milliseconds)
        {
            lock (_lock)
            {
                if (_running)
                {
                    Bucket bucket = GetOrAdd(_files, _fileOrder, string.IsNullOrEmpty(filePath) ? "<unknown>" : filePath);
                    bucket.Reads++;
                    bucket.ReadMilliseconds += milliseconds;
                    if (bucket.Stage == null)
                    {
                        bucket.Stage = _currentStage;
                    }
                }
            }
        }

        // PORTED_RVA: 0x4b3dea0
        [Conditional("UNITY_EDITOR")]
        public static void RecordParse(string filePath, int characters, double milliseconds)
        {
            lock (_lock)
            {
                if (_running)
                {
                    Bucket fileBucket = GetOrAdd(_files, _fileOrder, string.IsNullOrEmpty(filePath) ? "<unknown>" : filePath);
                    fileBucket.Hits++;
                    fileBucket.Bytes += characters;
                    fileBucket.Milliseconds += milliseconds;
                    if (fileBucket.Stage == null)
                    {
                        fileBucket.Stage = _currentStage;
                    }

                    string stageKey = _currentStage ?? string.Empty;
                    Bucket parseBucket = GetOrAdd(_parseByStage, null, stageKey);
                    parseBucket.Hits++;
                    parseBucket.Bytes += characters;
                    parseBucket.Milliseconds += milliseconds;
                    if (_currentCategory != null)
                    {
                        _currentCategoryParseMilliseconds += milliseconds;
                    }
                }
            }
        }

        // PORTED_RVA: 0x4b3e180
        [Conditional("UNITY_EDITOR")]
        public static void Note(string note)
        {
            lock (_lock)
            {
                if (_running)
                {
                    _notes.Add(note);
                }
            }
        }

        // PORTED_RVA: 0x4b3e334
        [Conditional("UNITY_EDITOR")]
        public static void Report()
        {
            string summary;
            lock (_lock)
            {
                if (!_running)
                {
                    return;
                }

                CloseCategory();
                CloseStage();
                double totalMilliseconds = ElapsedSince(_sessionStart);
                summary = BuildSummary(totalMilliseconds);
                Reset();
            }

            UnityEngine.Debug.Log(summary);
        }

        // PORTED_RVA: 0x4b3e570
        private static string BuildSummary(double totalMilliseconds)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append("[ReferencesProfiler] ").Append(_title).Append(" — всего ").Append(Format(totalMilliseconds)).AppendLine();
            foreach (string note in _notes)
            {
                builder.Append("  ").AppendLine(note);
            }

            AppendParseTotal(builder);
            builder.AppendLine("  стадии:");
            foreach (string stage in _stageOrder)
            {
                Bucket stageBucket = _stages[stage];
                builder.Append("    ").Append(stage).Append(": ").Append(Format(stageBucket.Milliseconds));
                if (_parseByStage.TryGetValue(stage, out Bucket parseBucket))
                {
                    builder.Append(", парсинг json (сумма по потокам) ")
                        .Append(Format(parseBucket.Milliseconds))
                        .Append(" (")
                        .Append(parseBucket.Hits)
                        .Append(" файл(ов), ")
                        .Append(FormatSize(parseBucket.Bytes))
                        .Append(')');
                }

                double categoriesSum = SumCategories(stage);
                if (categoriesSum > 0.0)
                {
                    builder.Append(", по категориям ")
                        .Append(Format(categoriesSum))
                        .Append(", вне категорий ")
                        .Append(Format(stageBucket.Milliseconds - categoriesSum));
                }

                builder.AppendLine();
            }

            AppendTop(builder, "  самые долгие категории (построение описаний):", _categories, _categoryOrder, false);
            AppendTop(builder, "  самые долгие файлы (парсинг json, время потока под нагрузкой):", _files, _fileOrder, true);
            return builder.ToString();
        }

        // PORTED_RVA: 0x4b3ee30
        private static void AppendParseTotal(StringBuilder builder)
        {
            double parseMilliseconds = 0.0;
            double readMilliseconds = 0.0;
            long totalBytes = 0L;
            int parseHits = 0;
            int readCount = 0;
            foreach (string file in _fileOrder)
            {
                Bucket bucket = _files[file];
                parseMilliseconds += bucket.Milliseconds;
                readMilliseconds += bucket.ReadMilliseconds;
                totalBytes += bucket.Bytes;
                parseHits += bucket.Hits;
                readCount += bucket.Reads;
            }

            if (readCount > 0)
            {
                builder.Append("  чтение файлов с диска, сумма по потокам: ")
                    .Append(Format(readMilliseconds))
                    .Append(" (")
                    .Append(readCount)
                    .Append(" файл(ов), ")
                    .Append(Format(readMilliseconds / readCount))
                    .Append(" на файл)")
                    .AppendLine();
            }

            if (parseHits == 0)
            {
                return;
            }

            builder.Append("  парсинг json, сумма по потокам: ")
                .Append(Format(parseMilliseconds))
                .Append(" (")
                .Append(parseHits)
                .Append(" файл(ов), ")
                .Append(FormatSize(totalBytes))
                .Append(')')
                .AppendLine();
            builder.AppendLine("  (суммы по потокам больше времени стадии — это ожидаемо при параллельной загрузке)");
        }

        // PORTED_RVA: 0x4b3f518
        private static void AppendTop(StringBuilder builder, string header, Dictionary<string, Bucket> buckets, List<string> order, bool withSize)
        {
            if (order.Count == 0)
            {
                return;
            }

            builder.AppendLine(header);
            List<string> sorted = new List<string>(order);
            sorted.Sort((left, right) => buckets[right].Milliseconds.CompareTo(buckets[left].Milliseconds));
            int count = Math.Min(TopEntriesInConsole, sorted.Count);
            for (int i = 0; i < count; i++)
            {
                Bucket bucket = buckets[sorted[i]];
                builder.Append("    ").Append(ShortName(sorted[i])).Append(": ").Append(Format(bucket.Milliseconds));
                if (withSize)
                {
                    builder.Append(" (").Append(FormatSize(bucket.Bytes)).Append(')');
                }

                if (bucket.ReadMilliseconds > 0.0)
                {
                    builder.Append(" (+ чтение ").Append(Format(bucket.ReadMilliseconds)).Append(')');
                }

                if (bucket.ParseMilliseconds > 0.0)
                {
                    builder.Append(" (из них парсинг json ").Append(Format(bucket.ParseMilliseconds)).Append(')');
                }

                builder.AppendLine();
            }

            if (sorted.Count > count)
            {
                builder.Append("    ... ещё ").Append(sorted.Count - count).Append(" запис(ей) не показано").AppendLine();
            }
        }

        // PORTED_RVA: 0x4b3f320
        private static double SumCategories(string stage)
        {
            double sum = 0.0;
            foreach (string category in _categoryOrder)
            {
                Bucket bucket = _categories[category];
                if (string.Equals(bucket.Stage, stage, StringComparison.Ordinal))
                {
                    sum += bucket.Milliseconds;
                }
            }

            return sum;
        }

        // PORTED_RVA: 0x4b3d69c
        private static void CloseCategory()
        {
            if (_currentCategory == null)
            {
                return;
            }

            Bucket bucket = GetOrAdd(_categories, _categoryOrder, _currentCategory);
            bucket.Milliseconds += ElapsedSince(_categoryStart);
            bucket.Hits++;
            bucket.ParseMilliseconds += _currentCategoryParseMilliseconds;
            if (bucket.Stage == null)
            {
                bucket.Stage = _currentStage;
            }

            _currentCategory = null;
            _currentCategoryParseMilliseconds = 0.0;
        }

        // PORTED_RVA: 0x4b3d7c8
        private static void CloseStage()
        {
            if (_currentStage == null)
            {
                return;
            }

            Bucket bucket = GetOrAdd(_stages, _stageOrder, _currentStage);
            bucket.Milliseconds += ElapsedSince(_stageStart);
            bucket.Hits++;
            _currentStage = null;
        }

        // PORTED_RVA: 0x4b3dd60
        private static Bucket GetOrAdd(Dictionary<string, Bucket> buckets, List<string> order, string key)
        {
            if (!buckets.TryGetValue(key, out Bucket bucket))
            {
                bucket = new Bucket();
                buckets[key] = bucket;
                order?.Add(key);
            }

            return bucket;
        }

        // PORTED_RVA: 0x4b3d320
        private static void Reset()
        {
            _running = false;
            _title = null;
            _currentStage = null;
            _currentCategory = null;
            _currentCategoryParseMilliseconds = 0.0;
            _categories.Clear();
            _categoryOrder.Clear();
            _files.Clear();
            _fileOrder.Clear();
            _stages.Clear();
            _stageOrder.Clear();
            _parseByStage.Clear();
            _notes.Clear();
        }

        // PORTED_RVA: 0x4b3e4f0
        private static double ElapsedSince(long timestamp)
        {
            return (Stopwatch.GetTimestamp() - timestamp) * 1000.0 / Stopwatch.Frequency;
        }

        // PORTED_RVA: 0x4b3ed24
        private static string Format(double milliseconds)
        {
            if (milliseconds >= 1000.0)
            {
                return (milliseconds / 1000.0).ToString("F2", CultureInfo.InvariantCulture) + " s";
            }

            return milliseconds.ToString("F1", CultureInfo.InvariantCulture) + " ms";
        }

        // PORTED_RVA: 0x4b3f238
        private static string FormatSize(long bytes)
        {
            if (bytes >= 1048576L)
            {
                return (bytes / 1048576.0).ToString("F1", CultureInfo.InvariantCulture) + " MB";
            }

            return (bytes / 1024.0).ToString("F1", CultureInfo.InvariantCulture) + " KB";
        }

        // PORTED_RVA: 0x4b3fa00
        private static string ShortName(string name)
        {
            int idx = name.LastIndexOfAny(_pathSeparators);
            return idx < 0 ? name : name.Substring(idx + 1);
        }
    }
}
