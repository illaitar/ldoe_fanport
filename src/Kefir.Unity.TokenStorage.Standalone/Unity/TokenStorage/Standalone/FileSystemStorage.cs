// PORTED_CLASS: Unity.TokenStorage.Standalone.FileSystemStorage
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Maybe;
using Framework.Core.Unit;
using Unity.TokenStorage.Core;
using UnityEngine;

#pragma warning disable CS1998

namespace Unity.TokenStorage.Standalone
{
    public class FileSystemStorage : IDataStorage
    {
        private readonly string _pathDirectory;
        private readonly Right<string, Unit> _unitRightRequest;
        private readonly Right<string, IMaybe<string>> _nothingGetRequest;
        private readonly Right<string, IMaybe<Dictionary<string, string>>> _nothingGetAllRequest;

        // PORTED_RVA: 0x8c606f0
        public FileSystemStorage()
        {
            _pathDirectory = Application.persistentDataPath + "/FileTokenStorage";
            _unitRightRequest = new Right<string, Unit>(Unit.unit);
            _nothingGetRequest = new Right<string, IMaybe<string>>(new Nothing<string>());
            _nothingGetAllRequest = new Right<string, IMaybe<Dictionary<string, string>>>(new Nothing<Dictionary<string, string>>());
        }

        // PORTED_RVA: 0x8c5ffe4
        // PORTED_RVA: 0x8c61be4
        // PORTED_RVA: 0x8c6202c
        public async IAwaiter<IEither<string, Unit>> Put(string key, string value)
        {
            string fileName = "auth_" + key;
            string tempFile = Path.Combine(_pathDirectory, "temp" + fileName);
            string file = Path.Combine(_pathDirectory, fileName);
            try
            {
                Directory.CreateDirectory(_pathDirectory);
                WriteAllTextDurable(tempFile, value);
            }
            catch (Exception ex)
            {
                SafeDeleteFile(tempFile);
                return new Left<string, Unit>(fileName + " write error: " + ex.Message);
            }

            try
            {
                if (File.Exists(file))
                {
                    File.Replace(tempFile, file, null, true);
                }
                else
                {
                    File.Move(tempFile, file);
                }

                return _unitRightRequest;
            }
            catch (Exception ex)
            {
                SafeDeleteFile(tempFile);
                return new Left<string, Unit>(fileName + " commit error: " + ex.Message);
            }
        }

        // PORTED_RVA: 0x8c600e0
        // PORTED_RVA: 0x8c61310
        // PORTED_RVA: 0x8c6166c
        public async IAwaiter<IEither<string, IMaybe<string>>> Get(string key)
        {
            string fileName = "auth_" + key;
            try
            {
                string file = Path.Combine(_pathDirectory, fileName);
                if (CanReadFile(file, out string value))
                {
                    return new Right<string, IMaybe<string>>(new Just<string>(value));
                }

                return _nothingGetRequest;
            }
            catch (Exception ex)
            {
                return new Left<string, IMaybe<string>>(fileName + " read error: " + ex.Message);
            }
        }

        // PORTED_RVA: 0x8c601c4
        // PORTED_RVA: 0x8c616c4
        // PORTED_RVA: 0x8c61b8c
        public async IAwaiter<IEither<string, IMaybe<Dictionary<string, string>>>> GetAll()
        {
            try
            {
                var result = new Dictionary<string, string>();
                if (Directory.Exists(_pathDirectory))
                {
                    string[] files = Directory.GetFiles(_pathDirectory);
                    for (int i = 0; i < files.Length; i++)
                    {
                        string file = files[i];
                        string fileName = Path.GetFileName(file);
                        if (fileName.StartsWith("auth_", StringComparison.Ordinal) && CanReadFile(file, out string value))
                        {
                            string key = fileName.Substring("auth_".Length, fileName.Length - "auth_".Length);
                            result[key] = value;
                        }
                    }

                    if (result.Count > 0)
                    {
                        return new Right<string, IMaybe<Dictionary<string, string>>>(new Just<Dictionary<string, string>>(result));
                    }
                }

                return _nothingGetAllRequest;
            }
            catch (Exception ex)
            {
                return new Left<string, IMaybe<Dictionary<string, string>>>("read all error: " + ex.Message);
            }
        }

        // PORTED_RVA: 0x8c6028c
        // PORTED_RVA: 0x8c60918
        // PORTED_RVA: 0x8c60cf8
        public async IAwaiter<IEither<string, Unit>> Delete(string key)
        {
            if (!Directory.Exists(_pathDirectory))
            {
                return _unitRightRequest;
            }

            string fileName = "auth_" + key;
            string file = Path.Combine(_pathDirectory, fileName);
            string tempFile = Path.Combine(_pathDirectory, "temp" + fileName);
            try
            {
                File.Delete(file);
                return _unitRightRequest;
            }
            catch (Exception ex)
            {
                return new Left<string, Unit>(fileName + " delete error: " + ex.Message);
            }
            finally
            {
                SafeDeleteFile(tempFile);
            }
        }

        // PORTED_RVA: 0x8c60370
        // PORTED_RVA: 0x8c60d50
        // PORTED_RVA: 0x8c612b8
        public async IAwaiter<IEither<string, Unit>> DeleteAll()
        {
            try
            {
                if (Directory.Exists(_pathDirectory))
                {
                    string[] files = Directory.GetFiles(_pathDirectory);
                    var errors = new List<string>();
                    for (int i = 0; i < files.Length; i++)
                    {
                        string file = files[i];
                        string fileName = Path.GetFileName(file);
                        if (fileName.StartsWith("auth_", StringComparison.Ordinal) || fileName.StartsWith("tempauth_", StringComparison.Ordinal))
                        {
                            try
                            {
                                File.Delete(file);
                            }
                            catch (Exception ex)
                            {
                                errors.Add(fileName + ": " + ex.Message);
                            }
                        }
                    }

                    if (errors.Count > 0)
                    {
                        return new Left<string, Unit>("delete all error: " + string.Join("; ", errors));
                    }
                }

                return _unitRightRequest;
            }
            catch (Exception ex)
            {
                return new Left<string, Unit>("delete all error: " + ex.Message);
            }
        }

        // PORTED_RVA: 0x8c60438
        private static bool CanReadFile(string file, out string value)
        {
            if (!File.Exists(file))
            {
                value = null;
                return false;
            }

            value = File.ReadAllText(file);
            return !string.IsNullOrEmpty(value);
        }

        // PORTED_RVA: 0x8c604a8
        private static void WriteAllTextDurable(string file, string value)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(value);
            using (var fileStream = new FileStream(file, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                fileStream.Write(bytes, 0, bytes.Length);
                fileStream.Flush(true);
            }
        }

        // PORTED_RVA: 0x8c6066c
        private static void SafeDeleteFile(string file)
        {
            try
            {
                File.Delete(file);
            }
            catch (Exception)
            {
            }
        }
    }
}
