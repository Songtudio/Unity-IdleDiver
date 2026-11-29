using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using Cysharp.Threading.Tasks;
using Map;
using NUnit.Framework;
using Player;
using Popup;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Utility;
using TMPro;
using UnityEngine.UI;
using UnityScene = UnityEngine.SceneManagement.Scene;
using Object = UnityEngine.Object;

namespace GameChangers.Tests.PlayMode {
    public sealed class GameFlowTests {
        // 실제 씬의 싱글턴은 그대로 사용하고 저장 경로만 임시 파일로 격리함.
        private static readonly FieldInfo SavePath = typeof(SaveManager)
            .GetField("saveFilePath", BindingFlags.Instance | BindingFlags.NonPublic);

        private string testFile;
        private object prevPath;
        private UnityScene testScene;

        [UnityTest]
        public IEnumerator BootRestoresRunAndRebirthPersistsUpgradeAndReward() => UniTask.ToCoroutine(async () => {
            await BootGame();
            var saves = SaveManager.Instance;
            var stage = GameManager.Instance.CurrentStageManager;
            Assert.That(stage.StageNumber, Is.EqualTo(4));
            Assert.That(stage.RemainingFishCount, Is.EqualTo(3));
            Assert.That(saves.Coins, Is.EqualTo(250));

            var rebirth = RebirthManager.Instance;
            Assert.That(rebirth.PendingReward, Is.EqualTo(3));
            Assert.That(rebirth.TryUpgrade(RebirthUpgrade.Harpoon), Is.True);
            var upgraded = ReadSave();
            Assert.That(upgraded.rebirth.coins, Is.EqualTo(2));
            Assert.That(upgraded.rebirth.levels[(int)RebirthUpgrade.Harpoon], Is.EqualTo(1));
            Assert.That(upgraded.fishLeft, Is.EqualTo(new[] { 2, 1, 0 }));

            Assert.That(await rebirth.TryRebirthAsync(), Is.True);
            Assert.That(stage.StageNumber, Is.EqualTo(1));
            Assert.That(stage.RemainingFishCount, Is.EqualTo(50));
            Assert.That(saves.Coins, Is.Zero);
            Assert.That(rebirth.Pearls, Is.EqualTo(5));
            var harpoon = (Harpoon)WeaponManager.Instance.Equipments[0];
            Assert.That(harpoon.Level, Is.EqualTo(1));
            Assert.That(harpoon.MaxHitCount, Is.EqualTo(2));
            Assert.That(ReadSave().rebirthCount, Is.EqualTo(1));
        });

        [UnityTest]
        public IEnumerator UnlockChoiceCancelKeepsCoinsAndSelectionSpendsOneUnlockCost() => UniTask.ToCoroutine(async () => {
            await BootGame();
            var button = GameObject.Find("UnlockButton").GetComponent<Button>();
            var weapons = WeaponManager.Instance;
            long startingCoins = SaveManager.Instance.Coins;

            Assert.That(button.interactable, Is.True);
            button.onClick.Invoke();
            Assert.That(button.interactable, Is.False);
            Assert.That(Object.FindFirstObjectByType<ChoicePopup>(), Is.Not.Null);
            PopupManager.Instance.CloseTop();
            await UniTask.WaitUntil(() => button.interactable).Timeout(TimeSpan.FromSeconds(4));
            Assert.That(SaveManager.Instance.Coins, Is.EqualTo(startingCoins));
            Assert.That(weapons.Equipments.Count, Is.EqualTo(1));

            button.onClick.Invoke();
            var options = Object.FindFirstObjectByType<ChoicePopup>().GetComponentsInChildren<ChoicePopupElem>();
            Assert.That(options.Length, Is.EqualTo(2));
            string first = options[0].GetComponentInChildren<TMP_Text>().text;
            string second = options[1].GetComponentInChildren<TMP_Text>().text;
            Assert.That(first, Is.Not.EqualTo(second));
            Assert.That(first, Is.Not.EqualTo("Harpoon"));
            Assert.That(second, Is.Not.EqualTo("Harpoon"));
            options[0].GetComponentInChildren<Button>().onClick.Invoke();
            await UniTask.WaitUntil(() => weapons.Equipments.Count == 2).Timeout(TimeSpan.FromSeconds(4));

            Assert.That(SaveManager.Instance.Coins, Is.EqualTo(startingCoins - 60));
            Assert.That(weapons.Equipments[1].DisplayName, Is.EqualTo(first));
            Assert.That(weapons.Equipments[1].UnlockOrder, Is.EqualTo(1));
            Assert.That(weapons.UnlockCost, Is.EqualTo(180));
        });


        [UnityTest]
        public IEnumerator FinalClearWaitsForSettingsToClose() => UniTask.ToCoroutine(async () => {
            await BootGame(StageManager.MaxStage);
            GameObject.Find("Settings").GetComponent<Button>().onClick.Invoke();
            var settings = Object.FindFirstObjectByType<SettingPopup>();
            Assert.That(settings, Is.Not.Null);

            ClearCurrentStage();
            Assert.That(Object.FindFirstObjectByType<RebirthPopup>(), Is.Null);

            await UniTask.NextFrame();
            FindPopupButton(settings, "CloseButton").onClick.Invoke();
            await WaitForForcedRebirth();
        });

        [UnityTest]
        public IEnumerator FinalClearWaitsForManualRebirthPopupToClose() => UniTask.ToCoroutine(async () => {
            await BootGame(StageManager.MaxStage);
            GameObject.Find("Rebirth").GetComponent<Button>().onClick.Invoke();
            var manual = Object.FindFirstObjectByType<RebirthPopup>();
            Assert.That(manual, Is.Not.Null);

            ClearCurrentStage();
            Assert.That(Object.FindFirstObjectByType<RebirthPopup>(), Is.SameAs(manual));

            await UniTask.NextFrame();
            var close = FindPopupButton(manual, "CloseButton");
            Assert.That(close.gameObject.activeInHierarchy, Is.True);
            close.onClick.Invoke();
            await WaitForForcedRebirth();
        });

        [UnityTest]
        public IEnumerator PendingRebirthDoesNotOpenAfterMainIsDisabled() => UniTask.ToCoroutine(async () => {
            await BootGame(StageManager.MaxStage);
            GameObject.Find("Settings").GetComponent<Button>().onClick.Invoke();
            ClearCurrentStage();

            PopupManager.Instance.CloseTop();
            Object.FindFirstObjectByType<global::Scene.MainSceneHandler>().enabled = false;
            await UniTask.NextFrame();
            await UniTask.NextFrame();
            Assert.That(Object.FindFirstObjectByType<RebirthPopup>(), Is.Null);
        });


        private static void ClearCurrentStage() {
            var stage = GameManager.Instance.CurrentStageManager;
            foreach (var fish in Object.FindObjectsByType<FishBase>(FindObjectsSortMode.None)) {
                stage.DamageFish(fish, fish.Health);
            }
            Assert.That(stage.IsAllCleared, Is.True);
        }

        private static async UniTask WaitForForcedRebirth() {
            await UniTask.WaitUntil(static () => Object.FindFirstObjectByType<RebirthPopup>() != null)
                .Timeout(TimeSpan.FromSeconds(4));

            var popups = Object.FindObjectsByType<RebirthPopup>(FindObjectsSortMode.None);
            Assert.That(popups.Length, Is.EqualTo(1));
            var close = FindPopupButton(popups[0], "CloseButton");
            Assert.That(close.gameObject.activeSelf, Is.False);
        }

        private static Button FindPopupButton(PopupHandler popup, string buttonName) {
            return popup.GetComponentsInChildren<Button>(true).Single(button => button.name == buttonName);
        }


        [UnityTearDown]
        public IEnumerator UnloadGame() => UniTask.ToCoroutine(async () => {
            if (testFile == null) return;

            try {
                PopupManager.Instance.CloseAll();
                SceneManager.SetActiveScene(testScene);
                await UnloadIfLoaded("Main");
                await UnloadIfLoaded("Splash");

                var game = GameManager.Instance;
                var pool = ObjectPooling.Instance;
                if (game != null && pool != null) {
                    game.CurrentStageManager.Release();
                    pool.ClearAll();
                }
                if (game != null) {
                    Object.Destroy(game.gameObject);
                }
                if (pool != null) {
                    Object.Destroy(pool.gameObject);
                }
                await UniTask.NextFrame();
            } finally {
                SavePath.SetValue(SaveManager.Instance, prevPath);
                File.Delete(testFile);
                testFile = null;
            }
        });

        private async UniTask BootGame(int stageNumber = 4) {
            Assert.That(GameManager.Instance == null && ObjectPooling.Instance == null, Is.True);
            Assert.That(SavePath, Is.Not.Null);
            testScene = SceneManager.GetActiveScene();
            testFile = Path.Combine(Path.GetTempPath(), $"GameChangersFlow-{Guid.NewGuid():N}.json");
            var saves = SaveManager.Instance;
            prevPath = SavePath.GetValue(saves);
            SavePath.SetValue(saves, testFile);
            var fixture = new PlayerSaveData {
                currentStage = stageNumber,
                highestClearedStage = stageNumber - 1,
                fishLeft = new[] { 2, 1, 0 },
                coins = 250,
                rebirth = new RebirthSaveData { coins = 4 }
            };
            File.WriteAllText(testFile, JsonUtility.ToJson(fixture));

            SceneManager.sceneLoaded += HoldPlayer;
            try {
                await SceneManager.LoadSceneAsync("Splash", LoadSceneMode.Additive).ToUniTask();
                await UniTask.WaitUntil(static () => SceneManager.GetActiveScene().name == "Main")
                    .Timeout(TimeSpan.FromSeconds(8));
                await UniTask.WaitUntil(static () => !SceneManager.GetSceneByName("Splash").isLoaded)
                    .Timeout(TimeSpan.FromSeconds(4));
            } finally {
                SceneManager.sceneLoaded -= HoldPlayer;
            }
        }

        private PlayerSaveData ReadSave() => JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(testFile));

        private static void HoldPlayer(UnityScene scene, LoadSceneMode mode) {
            if (scene.name != "Main") return;

            var player = Object.FindFirstObjectByType<PlayerFSM>();
            GameManager.Instance.InitializePlayer(player);
            player.enabled = false;
        }

        private static async UniTask UnloadIfLoaded(string name) {
            var scene = SceneManager.GetSceneByName(name);
            if (scene.isLoaded) {
                await SceneManager.UnloadSceneAsync(scene).ToUniTask();
            }
        }
    }
}