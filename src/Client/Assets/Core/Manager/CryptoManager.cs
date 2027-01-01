using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Assets.Core.Any;
using Assets.Core.Helpers;
using Assets.Core.Manager.Requests;
using Assets.Core.Manager.Requests.Socket;
using Assets.Core.Models.Description;
using Client.Auth.Storage.UidAuth;
using Client.Models.References;
using Extensions;
using fastJSON;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;
using Models.Model.Long;
using Models.Unit;
using UnityEngine;
using Timer = Assets.Core.Any.Timer;

namespace Assets.Core.Manager
{
    public class CryptoManager : ManagerBase
    {
        private static Timer _saveTimer = new Timer(5.0);
        private const int SaveErrorThresholdMs = 2000;
        private static bool _locked;
        private static bool _forcedSave;
        private const int MaxSave = 5;
        private const float WaitSecondsBeforeSendSave = 0.5f;

        private readonly Dictionary<string, ISaveManager> _saveManagers = new Descriptions<ISaveManager>();
        private readonly Timer _sendSaveTimer = new Timer(0.5);
        private readonly ArrayPool<byte> _bytePool = ArrayPool<byte>.Shared;
        private readonly StringBuilder _sbBuffer = new StringBuilder(256);
        private Queue<string> _queue = new Queue<string>();
        private Dictionary<string, string> _saveParam;
        private Coroutine _saveDataCoroutine;
        private string _pathPatch;
        private string _pathLocalCommands;
        private string _pathSave;
        private bool _managersInited;
        private bool _isSendingSave;
        private string _pathTempSave;
        private string _oldUId;
        private string _pathDir;
        private double _sendSaveCreated = -1.0;
        private bool _sendSaveIsRestricted;
        private bool _queueDirty;
        private DateTime _lastSaveTryTs;
        private IUidAuthStore _uidAuthStore;
        private Action<Request, string> _saveCallbackAckAction;
        private Action<Request, string> _saveCallbackErrorAction;
        private byte[] _lastSavedState = Array.Empty<byte>();
        private readonly List<Awaiter<IEither<IValue, IValue>>> _pendingSaveAwaiters = new List<Awaiter<IEither<IValue, IValue>>>(1);

        public static bool Locked => Volatile.Read(ref _locked);
        public static bool Dirty { get; private set; }
        public static int LastChangeTs { get; set; }
        public bool SaveInProgress => _saveDataCoroutine != null;
        public SavePatchFileJob PatchJob { get; private set; }
        public SaveLocalCommandsFileJob LocalCommandsJob { get; private set; }
        public long? LastBlobSaveVersion { get; private set; }
        public bool IsSendSaveRestricted => _sendSaveIsRestricted;
        public IUidAuthStore UidAuthStore => _uidAuthStore;

        public CryptoManager()
        {
        }

        protected override IAwaiter<Unit> OnInit(GameManager manager, IDictionary<string, object> data)
        {
            if (_saveCallbackAckAction == null)
            {
                _saveCallbackAckAction = SaveCallbackAck;
            }
            if (_saveCallbackErrorAction == null)
            {
                _saveCallbackErrorAction = SaveCallbackError;
            }

            string root = SaveRootPath.Get();
            Directory.CreateDirectory(root);
            _pathSave = Path.Combine(root, "asn.fdat");
            _pathTempSave = Path.Combine(root, "tmp_asn.fdat");
            if (manager != null)
            {
                _saveTimer = CreateSaveTimer(manager);
            }

            _pathDir = root;
            _pathPatch = Path.Combine(_pathDir, "tmp_info.dat");
            _pathLocalCommands = Path.Combine(_pathDir, "local_info.dat");
            _lastSaveTryTs = DateTime.Now;
            _uidAuthStore = new CompositeUidAuthStore(
                _pathDir,
                manager.Context.KeyStore,
                manager.Context.UidAuthAnalytics,
                manager.Context.ConnectionInfo.EnableTokenStorageAuth,
                manager.Context.ConnectionInfo.EnableCloudSaveAuth);
            _sendSaveIsRestricted = false;
            GetDataFiles();
            return CompletedAwaiter.Default<Unit>();
        }

        private Timer CreateSaveTimer(GameManager manager)
        {
            double waitTime = manager.Context.ConnectionInfo != null ? (double)manager.WaitSaveTime : -1.0;
            return new Timer(waitTime);
        }

        public void SetSaveManagers()
        {
            _saveManagers["player"] = Manager.PlayersManager;
            _saveManagers["locations"] = Manager.LocationsManager;
            _saveManagers["transactions"] = Manager.TransactionManager;
            _saveManagers["analytics"] = Manager.AnalyticsManager;
            PatchJob = new SavePatchFileJob(Manager.PlayersManager.Self, this);
            LocalCommandsJob = new SaveLocalCommandsFileJob(Manager.PlayersManager.Self, this, Manager.LocalCommandModelController);
            _managersInited = true;
        }

        private void GetFileData(string path)
        {
            _queue.Clear();
            string text = GetDataFromFile(path);
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            string[] lines = text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                if (_queue.Count >= MaxSave)
                {
                    return;
                }

                string line = lines[i];
                if (line.Length > 1)
                {
                    int idx = line.IndexOf("/aforr", StringComparison.Ordinal);
                    if (idx > 0)
                    {
                        line = line.Remove(0, idx);
                    }
                    _queue.Enqueue(line);
                }
            }
        }

        private void GetDataFiles()
        {
            GetFileData(_pathSave);
            if (_queue.Count == 0)
            {
                GetFileData(_pathTempSave);
            }

            if (_queue.Count < MaxSave)
            {
                int need = MaxSave - _queue.Count;
                for (int i = 0; i < need; i++)
                {
                    string fileName = string.Format("/aforr{0}{1}.sdat", UnityEngine.Random.Range(150000, 999999), i);
                    _queue.Enqueue(fileName);
                    using (new FileStream(_pathDir + fileName, FileMode.Create, FileAccess.Write, FileShare.None, 1024, FileOptions.WriteThrough))
                    {
                    }
                }
                _queueDirty = true;
                SaveCurrentFile();
            }
        }

        public IAwaiter<IValue> GetSocketAuth()
        {
            return _uidAuthStore.GetUidAuth();
        }

        public string LastSocketAuthStoreLabel()
        {
            if (_uidAuthStore is CompositeUidAuthStore composite && composite.LastReadStoreLabel != null)
            {
                return composite.LastReadStoreLabel;
            }
            return string.Empty;
        }

        public IAwaiter<IEither<IValue, IValue>> SaveSocketAuth(IValue data)
        {
            return _uidAuthStore.SaveUidAuth(data);
        }

        public IAwaiter<IEither<IValue, IValue>> DeleteSocketAuth()
        {
            return _uidAuthStore.DeleteUidAuth();
        }

        private string GetCurrentSave(string path)
        {
            try
            {
                string data = GetDataFromFile(_pathDir + path);
                if (!string.IsNullOrEmpty(data))
                {
                    ReadOnlySpan<byte> bytes = Convert.FromBase64String(data);
                    if (!DataUtility.CheckCompressedSize(bytes.ToArray(), 6291456))
                    {
                        return string.Empty;
                    }

                    try
                    {
                        byte[] decompressed = DataUtility.Decompress(bytes.ToArray(), CompressAlgorithm.LZ4);
                        return Encoding.UTF8.GetString(decompressed);
                    }
                    catch (Exception)
                    {
                        return Encoding.UTF8.GetString(bytes);
                    }
                }
                return string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        private IEnumerator SaveDataRoutine()
        {
            yield return null;
            yield return null;

            string fileName = _queue.Peek();
            _queue.Enqueue(_queue.Dequeue());
            string finalPath = _pathDir + fileName;
            string tempPath = finalPath + ".tmp";
            PrepareProducersForSave();
            SaveJob job = new SaveJob(_saveManagers, tempPath);
            yield return MakeLocalSave(job, LastChangeTs, tempPath, finalPath);
            _saveTimer.Restart();
            TryToEnqueueSaveToSend(job);
            _saveDataCoroutine = null;
        }

        public void DebugSaveIntoFile(string path)
        {
        }

        public void FlushSaveSync()
        {
            if (!_managersInited || Locked || LoadSpecialInfo.IsLoaded || _queue.Count == 0)
            {
                return;
            }
            if (!Dirty && !_forcedSave && _saveDataCoroutine == null)
            {
                return;
            }

            try
            {
                if (_saveDataCoroutine != null && Manager != null)
                {
                    Manager.StopCoroutine(_saveDataCoroutine);
                    _saveDataCoroutine = null;
                }

                string fileName = _queue.Peek();
                _queue.Enqueue(_queue.Dequeue());
                string finalPath = _pathDir + fileName;
                string tempPath = finalPath + ".tmp";
                PrepareProducersForSave();
                SaveJob job = new SaveJob(_saveManagers, tempPath);
                job.RunSync();
                if (string.IsNullOrEmpty(job.GetError()))
                {
                    AtomicFileCopy(tempPath, finalPath);
                    _queueDirty = true;
                    SaveCurrentFile();
                    Dirty = false;
                    _forcedSave = false;
                }
                else
                {
                    UnityEngine.Debug.LogError("[CryptoManager] FlushSaveSync error: " + job.GetError());
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
            }
        }

        private void PrepareProducersForSave()
        {
            Manager.ProducerService.PrepareForSave();
        }

        private void TryToEnqueueSaveToSend(SaveJob job)
        {
            // DISABLED_SCOPE: local disk save only in offline mode (skip remote BTL blob upload)
            _forcedSave = false;
        }

        private IEnumerator MakeLocalSave(SaveJob job, int lastChangeTs, string tempPath, string finalPath)
        {
            CrashlyticsManager.LogCustom("MakeLocalSave");
            job.Start();
            yield return job.WaitFor();

            int currentTs = LastChangeTs;
            LastChangeTs = 0;
            Dirty = false;

            string error = job.GetError();
            if (!string.IsNullOrEmpty(error))
            {
                bool isOtherError = error != SaveErrors.ChangeDataWhileSaving;
                // LDOE_PATCH: ChangeDataWhileSaving is a normal async retry condition (SetDirty retries next tick), not an error
                if (isOtherError)
                {
                    UnityEngine.Debug.LogError("[CryptoManager] MakeLocalSave error: " + error);
                }
                double elapsedMs = (DateTime.Now - _lastSaveTryTs).TotalMilliseconds;
                _saveTimer.Restart();
                _lastSaveTryTs = DateTime.Now;
                if (_forcedSave && lastChangeTs == currentTs)
                {
                    yield break;
                }
                SetDirty();
            }
            else if (lastChangeTs == currentTs)
            {
                AtomicFileCopy(tempPath, finalPath);
                _queueDirty = true;
                SaveCurrentFile();
            }
            else
            {
                SetDirty();
            }
        }

        public void SavePatchDataFile(char[] resultData, int length)
        {
            SaveDataFile(resultData, length, _pathPatch);
        }

        public void SaveLocalCommandsDataFile(char[] resultData, int length)
        {
            SaveDataFile(resultData, length, _pathLocalCommands);
        }

        private void SaveDataFile(char[] resultData, int length, string path)
        {
            if (resultData == null || length <= 0)
            {
                return;
            }

            StreamWriter writer = new StreamWriter(path, false);
            writer.Write(resultData, 0, length);
            writer.Close();
        }

        private void SendSave(Dictionary<string, string> saveParam)
        {
            if (_oldUId != Manager.GameSessionManager.UidSocket)
            {
                ClearSaveParameters();
                return;
            }

            if (!_sendSaveTimer.IsCompleted)
            {
                return;
            }

            _isSendingSave = true;
            long blobVersion = Manager.PlayersManager.Self.Context.SyncModels.UserTempUpdater.Entity.Get<ILong>("blob_version").Value;
            LastBlobSaveVersion = blobVersion + 1L;
            Manager.RequestManager.SendSocketWithBytesRequest("save", _lastSavedState, saveParam, _saveCallbackAckAction, _saveCallbackErrorAction);
        }

        public void SetLastBlobSaveVersion(long value)
        {
            LastBlobSaveVersion = value;
        }

        private void SaveCallbackError(Request request, string error)
        {
            string.IsNullOrEmpty(error);
            if (error == "load_lock" || error == "save_lock" || error == "migration_lock")
            {
                _isSendingSave = false;
                _sendSaveTimer.Reset(1.0);
                foreach (Awaiter<IEither<IValue, IValue>> awaiter in _pendingSaveAwaiters)
                {
                    awaiter.Complete(new Left<IValue, IValue>(new StringValue(error)));
                }
                _pendingSaveAwaiters.Clear();
                return;
            }

            if (string.IsNullOrEmpty(error))
            {
                return;
            }

            _isSendingSave = false;
            _sendSaveTimer.Reset(0.0);
            foreach (Awaiter<IEither<IValue, IValue>> awaiter in _pendingSaveAwaiters)
            {
                awaiter.Complete(new Left<IValue, IValue>(new StringValue(error)));
            }
            _pendingSaveAwaiters.Clear();
        }

        private void SaveCallbackAck(Request request, string response)
        {
            _sendSaveTimer.Restart();
            if (request.GetStatus() == RequestStatus.Ack)
            {
                _sendSaveTimer.Reset(10.0);
                foreach (Awaiter<IEither<IValue, IValue>> awaiter in _pendingSaveAwaiters)
                {
                    awaiter.Complete(global::Models.Extensions.ValueExtensions.Consts.EmptyRight);
                }
                _pendingSaveAwaiters.Clear();
            }
            ClearSaveParameters();
        }

        private void ClearSaveParameters()
        {
            _saveParam = null;
            Dirty = false;
            _isSendingSave = false;
            _sendSaveCreated = -1.0;
        }

        private void SaveCurrentFile()
        {
            if (!_queueDirty)
            {
                return;
            }

            try
            {
                _sbBuffer.Clear();
                int remaining = _queue.Count;
                foreach (string item in _queue)
                {
                    remaining--;
                    _sbBuffer.Append(item);
                    if (remaining != 0)
                    {
                        _sbBuffer.Append('\n');
                    }
                }

                File.WriteAllText(_pathTempSave, _sbBuffer.ToString());
                AtomicFileCopy(_pathTempSave, _pathSave);
            }
            catch (Exception ex)
            {
                AnalyticsManager.TrackClientError("save_current_file", ex.Message);
            }
            finally
            {
                _queueDirty = false;
            }
        }

        private string GetDataFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return string.Empty;
            }

            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.SequentialScan))
            {
                if (fs.Length == 0L)
                {
                    return string.Empty;
                }

                byte[] buffer = _bytePool.Rent((int)fs.Length);
                try
                {
                    int read = fs.Read(buffer, 0, (int)fs.Length);
                    return Encoding.UTF8.GetString(buffer, 0, read);
                }
                finally
                {
                    _bytePool.Return(buffer, false);
                }
            }
        }

        public override void Dispose()
        {
            _managersInited = false;
        }

        protected override void OnUpdate()
        {
            if (Locked)
            {
                ClearSaveParameters();
                return;
            }

            if (_managersInited && _saveDataCoroutine == null && !LoadSpecialInfo.IsLoaded)
            {
                _saveTimer.Update(Time.deltaTime);
                TryToStartSavingProgress();
                TryToSendSave();
            }

            if (!_isSendingSave)
            {
                _sendSaveTimer.Update(Time.deltaTime);
            }
        }

        private void TryToStartSavingProgress()
        {
            if ((_forcedSave && !_isSendingSave) || (Dirty && _saveTimer.IsCompleted))
            {
                SaveProgress();
            }
        }

        private void TryToSendSave()
        {
            if (!_isSendingSave && _saveParam != null && _sendSaveTimer.IsCompleted && CheckWaitingBeforeSendSave())
            {
                SendSave(_saveParam);
            }
        }

        private bool CheckWaitingBeforeSendSave()
        {
            if (_sendSaveCreated <= 0.0)
            {
                return false;
            }
            return _sendSaveCreated + WaitSecondsBeforeSendSave < Manager.Context.TsNow.Now;
        }

        private void SaveProgress()
        {
            _oldUId = Manager.PlayersManager.Self.Uid;
            _saveDataCoroutine = Manager.StartCoroutine(SaveDataRoutine());
        }

        private void LogSaveProgress()
        {
        }

        public IDictionary<string, object> GetData(string response, int size = -1)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(response);
                if (size < 0 || DataUtility.CheckCompressedSize(bytes, size))
                {
                    try
                    {
                        byte[] decompressed = DataUtility.Decompress(bytes, CompressAlgorithm.LZ4);
                        response = Encoding.UTF8.GetString(decompressed);
                    }
                    catch (Exception)
                    {
                        response = Encoding.UTF8.GetString(bytes);
                    }
                }
                return ParseSave(response);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public IDictionary<string, object> GetData(References references)
        {
            Queue<string> reversed = new Queue<string>(_queue.Reverse());
            for (int i = 0; i < reversed.Count; i++)
            {
                string file = reversed.Dequeue();
                reversed.Enqueue(file);
                string saveStr = GetCurrentSave(file);
                IDictionary<string, object> parsed = ParseSave(saveStr);
                if (parsed != null)
                {
                    _queue = new Queue<string>(reversed.Reverse());
                    SaveCurrentFile();
                    return parsed;
                }
            }

            _queue = new Queue<string>(reversed.Reverse());
            SaveCurrentFile();
            return GetEmptySave(references);
        }

        private IDictionary<string, object> ParseSave(string nodeStr)
        {
            try
            {
                return (IDictionary<string, object>)JSON.Parse(nodeStr, true);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static IDictionary<string, object> GetEmptySave(References references)
        {
            return RawNodeDeepCopy.Copy(references.PlayerNode);
        }

        public async IAwaiter<IEither<IValue, IValue>> DeleteAll()
        {
            foreach (string file in _queue)
            {
                string path = _pathDir + file;
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }

            _queue.Clear();
            for (int i = 0; i < MaxSave; i++)
            {
                string fileName = "/aforr" + UnityEngine.Random.Range(150000, 999999) + i + ".sdat";
                _queue.Enqueue(fileName);
                File.WriteAllText(_pathDir + fileName, string.Empty);
            }

            IEither<IValue, IValue> result = await DeleteSocketAuth();
            SaveCurrentFile();
            File.WriteAllText(_pathDir + "/kv.dat", "");
            return result;
        }

        public static void SetDirty()
        {
            if (!Locked)
            {
                Dirty = true;
            }
        }

        public static void SetForcedSave()
        {
            _forcedSave = true;
        }

        public IAwaiter<IEither<IValue, IValue>> WaitForSaveSendSuccess()
        {
            Awaiter<IEither<IValue, IValue>> awaiter = new Awaiter<IEither<IValue, IValue>>();
            _pendingSaveAwaiters.Add(awaiter);
            return awaiter;
        }

        public IDictionary<string, object> LoadPatch()
        {
            return LoadPatch(_pathPatch);
        }

        public IDictionary<string, object> LoadLocalCommands()
        {
            return LoadPatch(_pathLocalCommands);
        }

        private IDictionary<string, object> LoadPatch(string pathFile)
        {
            try
            {
                if (File.Exists(pathFile))
                {
                    string text = File.ReadAllText(pathFile);
                    if (!string.IsNullOrEmpty(text))
                    {
                        string xored = DataUtility.XorData(Manager.GameSessionManager.UidSocket.GetHashCode(), text);
                        return (IDictionary<string, object>)JSON.Parse(xored, false);
                    }
                }
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static void Lock()
        {
            Volatile.Write(ref _locked, true);
        }

        public static void Unlock()
        {
            Volatile.Write(ref _locked, false);
        }

        private static void AtomicFileCopy(string sourcePath, string destinationPath)
        {
            if (File.Exists(destinationPath))
            {
                File.Replace(sourcePath, destinationPath, null);
            }
            else
            {
                File.Move(sourcePath, destinationPath);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Dirty = false;
            _saveTimer = new Timer(5.0);
            LastChangeTs = 0;
            Volatile.Write(ref _locked, false);
            _forcedSave = false;
        }
    }
}
