// PORTED_CLASS: Client.Auth.Storage.DeviceIdFactory
using System;
using System.IO;
using Assets.Core.Any;
using UnityEngine;

namespace Client.Auth.Storage
{
    public static class DeviceIdFactory
    {
        private const string _editorFileName = "device_id.txt";
        private const string _editorPrefix = "editor_";
        private const string _devicePrefix = "dev_";

        // PORTED_RVA: 0x5352550
        public static string EditorFilePath => Path.Combine(Application.persistentDataPath, _editorFileName);

        // PORTED_RVA: 0x53525f0
        public static string CreateNew()
        {
            if (Platform.CurrentEnvironment == Platform.Environment.Editor)
            {
                string id = string.Format("{0}{1}", _editorPrefix, Guid.NewGuid());
                File.WriteAllText(EditorFilePath, id);
                return id;
            }

            return string.Format("{0}{1}", _devicePrefix, Guid.NewGuid());
        }

        // PORTED_RVA: 0x5352724
        public static string ReadEditorFileOrCreate()
        {
            string path = EditorFilePath;
            if (File.Exists(path))
            {
                string content = File.ReadAllText(path);
                if (!string.IsNullOrEmpty(content))
                {
                    return content;
                }
            }

            return CreateNew();
        }
    }
}
