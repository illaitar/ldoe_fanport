// PORTED_CLASS: LdoeClient.Controllers.Battle.ClientDebugger.BinaryEntitiesLogModel
using System;
using System.Collections.Generic;
using LdoeClient.Utils;

namespace LdoeClient.Controllers.Battle.ClientDebugger
{
    public class BinaryEntitiesLogModel : IBinaryEntitiesLogModel
    {
        private readonly IDictionary<string, string> _entitiesLogs = new Dictionary<string, string>();
        private string _playerLog;

        // PORTED_RVA: 0x8a82f2c
        // PORTED_RVA: 0x8a82f34
        public bool IsParseEnabled { get; set; }

        // PORTED_RVA: 0x8a824b0
        public BinaryEntitiesLogModel(bool isParseBinaryLogs)
        {
            IsParseEnabled = isParseBinaryLogs;
        }

        // PORTED_RVA: 0x8a82548
        public void AddPlayerLog(string playerLog, bool isWhole)
        {
            if (IsParseEnabled)
            {
                _playerLog = playerLog;
            }
        }

        // PORTED_RVA: 0x8a8255c
        public void AddEntityLog(string entityId, string log, bool isWhole)
        {
            if (IsParseEnabled)
            {
                AddLog(_entitiesLogs, entityId, log);
            }
        }

        // PORTED_RVA: 0x8a82578
        private void AddLog(IDictionary<string, string> logs, string entityId, string log)
        {
            if (logs.ContainsKey(entityId))
            {
                ClientLogger.LogWarningFormat(LogChannel.SYNC_BATTLE_UPDATE, "Same key {0} added to binary pars", entityId);
                return;
            }
            logs.Add(entityId, log);
        }

        // PORTED_RVA: 0x8a82730
        private void Clear()
        {
            _playerLog = string.Empty;
            _entitiesLogs.Clear();
        }

        // PORTED_RVA: 0x8a827f4
        public void Print(string serverStr, bool isWhole, DateTime dateTime, int frameCount)
        {
            string str;
            if (IsParseEnabled)
            {
                string timeStr = string.Format("<color=#7F7F7F>[{0:HH:mm:ss.fff}] frame: {1}</color> ", dateTime, frameCount);
                str = "[PARSE_BINARY] " + serverStr + "\n" + timeStr;
                PrintPlayer(str, out string playerStr);
                PrintOther(playerStr, out str);
            }
            else
            {
                str = serverStr;
            }
            ClientLogger.LogWarning(isWhole ? LogChannel.SYNC_BATTLE_WHOLE : LogChannel.SYNC_BATTLE_UPDATE, str);
            Clear();
        }

        // PORTED_RVA: 0x8a82964
        private void PrintPlayer(string log, out string str)
        {
            str = log;
            if (!string.IsNullOrEmpty(_playerLog))
            {
                str = str + "\n------------------------\nPlayer: " + _playerLog + "\n";
            }
        }

        // PORTED_RVA: 0x8a82a1c
        private void PrintOther(string log, out string str)
        {
            str = log;
            if (_entitiesLogs.Count > 0)
            {
                str += GetOtherLog(_entitiesLogs);
            }
        }

        // PORTED_RVA: 0x8a82b20
        private string GetOtherLog(IDictionary<string, string> logs)
        {
            string str = "\n------------------------\nEntities:\n";
            foreach (KeyValuePair<string, string> pair in logs)
            {
                str = str + pair.Key + ": " + pair.Value + "\n";
            }
            return str;
        }
    }
}
