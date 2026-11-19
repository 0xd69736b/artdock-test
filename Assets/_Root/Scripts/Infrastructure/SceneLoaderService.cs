using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Core.Infrastructure
{
    public class SceneLoaderService : IInitializable, IDisposable
    {

        private const float LOADED_PROGRESS = 0.9f;
        private CancellationTokenSource cancellationTokenSource;

        
        public event Action OnLoadStarted, OnLoadFinished;
        public bool IsLoading { get; set; }


        public void Initialize()
        {
            Init();
        }

        public void Dispose()
        {
            DeInit();
        }

        private void Init()
        {
            cancellationTokenSource = new CancellationTokenSource();
        }

        private void DeInit()
        {
            cancellationTokenSource.Cancel();
            cancellationTokenSource.Dispose();
            OnLoadStarted = null;
            OnLoadFinished = null;
        }

        public async void LoadScene(string sceneName, IProgress<float> progress)
        {
            await LoadSceneAsync(sceneName, progress, cancellation: cancellationTokenSource.Token);
        }

        public async Awaitable<bool> LoadSceneAsync(string sceneName, IProgress<float> progress = null, CancellationToken cancellation = default)
        {
            if (IsLoading)
                return false;

            IsLoading = true;

            try
            {
                OnLoadStarted?.Invoke();
                AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

                if (operation == null)
                    return false;

                while (!operation.isDone)
                {
                    if (cancellation.IsCancellationRequested || cancellationTokenSource.IsCancellationRequested)
                        return false;

                    progress?.Report(Mathf.Clamp01(operation.progress / LOADED_PROGRESS));
                    await Awaitable.NextFrameAsync();
                }

                progress?.Report(1f);
                return true;
            }
            finally
            {
                OnLoadFinished?.Invoke();
                IsLoading = false;
            }
        }

        
    }

}