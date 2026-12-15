using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scene {
    public class SplashSceneHandler : MonoBehaviour {
        [SerializeField] private GameObject loadingScreen;
        [SerializeField] private ProgressBar progressBar;

        private const string MainSceneName = "Main";
        private const float ReadyToActivate = .9f;

        private void Awake() {
            Application.targetFrameRate = 60;
        }

        private void Start() {
            ChangeSceneAsync(destroyCancellationToken).Forget(static exception => {
                if (exception is not OperationCanceledException) {
                    Debug.LogError(exception.ToString());
                }
            });
        }

        private async UniTask ChangeSceneAsync(CancellationToken token) {
            var splashScene = gameObject.scene;
            progressBar.Initialize();
            loadingScreen.SetActive(true);

            await GameManager.Instance.InitializeAsync(token);
            token.ThrowIfCancellationRequested();

            // 진행률
            var progress = Progress.CreateOnlyValueChanged<float>(value => {
                if (!token.IsCancellationRequested) {
                    progressBar.SetValue(Mathf.Clamp01(value / ReadyToActivate));
                }
            });
            await SceneManager.LoadSceneAsync(MainSceneName, LoadSceneMode.Additive).ToUniTask(progress);

            var mainScene = SceneManager.GetSceneByName(MainSceneName);
            if (token.IsCancellationRequested) {
                // 이미 시작한 씬 로드는 취소할 수 없어 로드가 끝난 뒤 정리함.
                if (mainScene.isLoaded && mainScene != SceneManager.GetActiveScene()) {
                    await SceneManager.UnloadSceneAsync(mainScene).ToUniTask();
                }
                return;
            }

            progressBar.SetValue(1f);
            SceneManager.SetActiveScene(mainScene);
            await SceneManager.UnloadSceneAsync(splashScene).ToUniTask();
        }
    }
}