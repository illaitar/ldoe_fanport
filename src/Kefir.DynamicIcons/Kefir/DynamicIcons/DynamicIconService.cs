// PORTED_CLASS: Kefir.DynamicIcons.DynamicIconService
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Kefir.DynamicIcons
{
    public class DynamicIconService : IDisposable
    {
        private readonly DynamicIconSettings _settings;
        private readonly IPhotoBoothResolver _resolver;
        private readonly ITextureInfoKeeper _keeper;
        private readonly Dictionary<int, Texture2D> _textures = new Dictionary<int, Texture2D>();
        private readonly Dictionary<int, TaskCompletionSource<Texture2D>> _tasks = new Dictionary<int, TaskCompletionSource<Texture2D>>();
        private Task _lastTask = Task.CompletedTask;

        // PORTED_RVA: 0x88ade5c
        public DynamicIconService(DynamicIconSettings settings, IPhotoBoothResolver resolver, ITextureInfoKeeper keeper)
        {
            _settings = settings;
            _resolver = resolver;
            _keeper = keeper;
        }

        // PORTED_RVA: 0x661b464
        // PORTED_RVA: 0x80d177c
        // PORTED_RVA: 0x80d2050
        public async Task<Texture2D> GetIconTexture<TDescriptor>(TDescriptor descriptor, string photoBoothId, CancellationToken token = default, bool allowCompression = true)
        {
            int hash = HashCode.Combine(photoBoothId, descriptor);
            if (_tasks.TryGetValue(hash, out TaskCompletionSource<Texture2D> existing))
            {
                return await existing.Task;
            }

            TaskCompletionSource<Texture2D> task = await Schedule(hash, token);
            Texture2D destination = null;
            try
            {
                destination = (_settings.EnableLocalCache && _keeper != null)
                    ? await GetIconTextureInternalWithCache(descriptor, photoBoothId, hash, allowCompression)
                    : GetIconTextureInternal(descriptor, photoBoothId, hash, allowCompression);
            }
            finally
            {
                task.SetResult(destination);
            }

            _tasks.Remove(hash);
            return destination;
        }

        // PORTED_RVA: 0x661bbf4
        // PORTED_RVA: 0x80d3608
        // PORTED_RVA: 0x80d3e84
        private async ValueTask<Texture2D> GetIconTextureInternalWithCache<TDescriptor>(TDescriptor descriptor, string photoBoothId, int hash, bool allowCompression = true)
        {
            IPhotoBooth<TDescriptor> photoBooth = _resolver.Get<TDescriptor>(photoBoothId);
            if (GetTexture(hash, out Texture2D destination))
            {
                return destination;
            }

            string fileName = string.Format("{0}_{1}", photoBoothId, descriptor.GetHashCode());
            if (_keeper.Load(fileName, out TextureInfo info) &&
                await RawTextureDataFileHelper.LoadTexture(Path.Combine(_settings.LocalCachePath, fileName), info, destination))
            {
                return destination;
            }

            photoBooth.Shot(descriptor, destination, allowCompression);
            await RawTextureDataFileHelper.SaveTexture(Path.Combine(_settings.LocalCachePath, fileName), destination);
            _keeper.Save(fileName, new TextureInfo
            {
                Format = destination.format,
                Size = destination.width,
            });
            return destination;
        }

        // PORTED_RVA: 0x661b82c
        private Texture2D GetIconTextureInternal<TDescriptor>(TDescriptor descriptor, string photoBoothId, int hash, bool allowCompression)
        {
            IPhotoBooth<TDescriptor> photoBooth = _resolver.Get<TDescriptor>(photoBoothId);
            if (!GetTexture(hash, out Texture2D texture))
            {
                photoBooth.Shot(descriptor, texture, allowCompression);
            }

            return texture;
        }

        // PORTED_RVA: 0x88adff0
        // PORTED_RVA: 0x88ae384
        // PORTED_RVA: 0x88ae8ec
        private async Task<TaskCompletionSource<Texture2D>> Schedule(int hash, CancellationToken token)
        {
            Task lastTask = _lastTask;
            TaskCompletionSource<Texture2D> task = new TaskCompletionSource<Texture2D>();
            _tasks.Add(hash, task);
            _lastTask = task.Task;
            await lastTask;
            if (token.IsCancellationRequested)
            {
                throw new OperationCanceledException("Icon rendering has been aborted");
            }

            await _settings.RenderingDelayBehavior.Delay(token);
            if (token.IsCancellationRequested)
            {
                throw new OperationCanceledException("Icon rendering has been aborted");
            }

            return task;
        }

        // PORTED_RVA: 0x88ae120
        private bool GetTexture(int hash, out Texture2D texture)
        {
            bool exists = _textures.TryGetValue(hash, out texture);
            if (!exists)
            {
                texture = new Texture2D(2, 2, TextureFormat.ARGB32, false, true);
                _textures.Add(hash, texture);
            }

            return exists;
        }

        // PORTED_RVA: 0x88ae210
        public void Dispose()
        {
            foreach (Texture2D texture in _textures.Values)
            {
                UnityEngine.Object.Destroy(texture);
            }
        }
    }
}
