using System;
using Cysharp.Threading.Tasks;
using UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scene {
    public class SplashSceneHandler : MonoBehaviour {
        [SerializeField] private GameObject loadingScreen;
        [SerializeField] private ProgressBar progressBar;

        private const string MainSceneName = "Main";
        private const float FakeLoadingProgress = 0.9f;

        private void Awake() {
            Application.targetFrameRate = 60;

            UniTaskScheduler.UnobservedTaskException += OnTaskException;
        }

        private void OnDestroy() {
            UniTaskScheduler.UnobservedTaskException -= OnTaskException;
        }

        private static void OnTaskException(Exception exception) {
            Debug.LogError(exception.ToString());
        }

        private void Start() {
            loadingScreen.gameObject.SetActive(false);
            ChangeSceneAsync().Forget();
        }

        private async UniTask ChangeSceneAsync() {
            var currentScene = SceneManager.GetActiveScene();

            // 다음 씬 Load
            var op = SceneManager.LoadSceneAsync(MainSceneName, LoadSceneMode.Additive);
            if (op == null) {
                Debug.LogError($"SceneController.ChangeScene::failed {MainSceneName}");
                return;
            }

            progressBar.Initialize();
            loadingScreen.gameObject.SetActive(true);

            op.allowSceneActivation = false;

            while (op.progress < FakeLoadingProgress) {
                float progress = Mathf.Clamp01(op.progress / 0.9f);
                progressBar.SetValue(progress);
                await UniTask.Yield();
            }

            await GameManager.Instance.InitializeAsync();
            op.allowSceneActivation = true;

            // fake loading
            float fakeProgress = FakeLoadingProgress;
            while (fakeProgress < 1f) {
                await UniTask.Delay(20);
                fakeProgress += 0.01f;
                progressBar.SetValue(fakeProgress);
            }
            await op.ToUniTask();

            // 다음 씬 Activate
            var loadedScene = SceneManager.GetSceneByName(MainSceneName);
            SceneManager.SetActiveScene(loadedScene);

            // 기존 씬 Unload
            op = SceneManager.UnloadSceneAsync(currentScene);
            if (op != null) {
                await op.ToUniTask();
            } else {
                Debug.LogError($"SceneController.ChangeSceneAdditive::failed unload {currentScene.name}");
            }
        }
    }
}