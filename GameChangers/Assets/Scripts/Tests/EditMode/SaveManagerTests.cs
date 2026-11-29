using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using Player;
using UnityEngine;
using Type = WeaponManager.WeaponType;

namespace GameChangers.Tests.EditMode {
    public sealed class SaveManagerTests : BalanceFixture {
        private string folder;
        private string path;
        private SaveManager save;

        [SetUp]
        public void CreateIsolatedSave() {
            folder = Path.Combine(Path.GetTempPath(), $"GameChangersTests-{Guid.NewGuid():N}");
            Directory.CreateDirectory(folder);
            path = Path.Combine(folder, "save.json");
            save = new SaveManager(path);
        }

        [TearDown]
        public void DeleteIsolatedSave() {
            if (File.Exists(path)) {
                File.Delete(path);
            }
            Directory.Delete(folder);
        }

        [Test]
        public async Task LoadWithoutFileStartsAtStageOneWithHarpoon() {
            save.Coins = 123;
            Weapons.AddWeapon(Weapons.CreateWeapon(Type.FishingNet));

            await save.LoadAsync().AsTask();

            Assert.That(save.SaveData.currentStage, Is.EqualTo(1));
            Assert.That(save.Coins, Is.Zero);
            Assert.That(save.SaveData.rebirth.levels.Length, Is.EqualTo(6));
            Assert.That(Weapons.Equipments.Count, Is.EqualTo(1));
            Assert.That(Weapons.Equipments[0], Is.TypeOf<Harpoon>());
            Assert.That(File.Exists(path), Is.False);
        }

        [Test]
        public async Task RoundTripRestoresRunAndEquipmentInUnlockOrder() {
            var data = save.SaveData;
            data.currentStage = 3;
            data.highestClearedStage = 2;
            data.fishLeft = new[] { 5, 4, 1 };
            data.coins = 444;
            data.oxygenTankUpgrades = 12;
            data.rebirthCount = 2;
            data.rebirth.coins = 7;
            data.rebirth.levels[(int)RebirthUpgrade.Harpoon] = 2;
            Weapons.Restore(new[] { Equipment(Type.ElectricShocker, 5, 1), Equipment(Type.Harpoon, 3, 0) });
            save.Save();
            Weapons.Restore(null);

            var loaded = new SaveManager(path);
            await loaded.LoadAsync().AsTask();

            Assert.That(loaded.SaveData.currentStage, Is.EqualTo(3));
            Assert.That(loaded.SaveData.highestClearedStage, Is.EqualTo(2));
            Assert.That(loaded.SaveData.fishLeft, Is.EqualTo(new[] { 5, 4, 1 }));
            Assert.That(loaded.Coins, Is.EqualTo(444));
            Assert.That(loaded.SaveData.oxygenTankUpgrades, Is.EqualTo(12));
            Assert.That(loaded.SaveData.rebirthCount, Is.EqualTo(2));
            Assert.That(loaded.SaveData.rebirth.coins, Is.EqualTo(7));
            Assert.That(loaded.SaveData.rebirth.levels[(int)RebirthUpgrade.Harpoon], Is.EqualTo(2));
            Assert.That(Weapons.Equipments.Count, Is.EqualTo(2));
            Assert.That(Weapons.Equipments[0].Type, Is.EqualTo(Type.Harpoon));
            Assert.That(Weapons.Equipments[0].Level, Is.EqualTo(3));
            Assert.That(Weapons.Equipments[1].Type, Is.EqualTo(Type.ElectricShocker));
            Assert.That(Weapons.Equipments[1].Level, Is.EqualTo(5));
            Assert.That(Weapons.Equipments[1].UnlockOrder, Is.EqualTo(1));
        }

        [Test]
        public async Task LegacySavePreservesExistingRebirthLevelsAndDropsDuplicateEquipment() {
            var legacy = new PlayerSaveData { currentStage = 2 };
            legacy.rebirth.levels = new[] { 2, 1 };
            legacy.equipment.Add(Equipment(Type.Harpoon, 3, 0));
            legacy.equipment.Add(Equipment(Type.Harpoon, 9, 1));
            File.WriteAllText(path, JsonUtility.ToJson(legacy));

            await save.LoadAsync().AsTask();

            Assert.That(save.SaveData.rebirth.levels, Is.EqualTo(new[] { 2, 1, 0, 0, 0, 0 }));
            Assert.That(Weapons.Equipments.Count, Is.EqualTo(1));
            Assert.That(Weapons.Equipments[0].Level, Is.EqualTo(3));
        }

        [Test]
        public async Task CanceledLoadDoesNotReplaceProgressOrNotify() {
            save.Coins = 123;
            var previous = save.SaveData;
            File.WriteAllText(path, JsonUtility.ToJson(new PlayerSaveData { currentStage = 4 }));
            using var cts = new CancellationTokenSource();
            cts.Cancel();
            int notifications = 0;
            save.CoinsChanged += () => notifications++;

            try {
                await save.LoadAsync(cts.Token).AsTask();
                Assert.Fail("취소된 로드가 완료됐어요.");
            } catch (OperationCanceledException) {
                Assert.That(save.SaveData, Is.SameAs(previous));
                Assert.That(save.Coins, Is.EqualTo(123));
                Assert.That(notifications, Is.Zero);
            }
        }

        [Test]
        public async Task UnreadableSaveDoesNotReplaceProgressOrOverwriteFile() {
            File.WriteAllText(path, "");
            save.Coins = 123;
            var previous = save.SaveData;

            try {
                await save.LoadAsync().AsTask();
                Assert.Fail("빈 저장 파일을 불러왔어요.");
            } catch (InvalidDataException) {
                Assert.That(save.SaveData, Is.SameAs(previous));
                Assert.That(save.Coins, Is.EqualTo(123));
                Assert.That(File.ReadAllText(path), Is.Empty);
            }
        }

        [Test]
        public async Task RebirthPersistsPermanentProgressAndClearsCurrentRun() {
            var data = save.SaveData;
            data.currentStage = 4;
            data.highestClearedStage = 3;
            data.fishLeft = new[] { 7, 1, 0 };
            data.coins = 900;
            data.oxygenTankUpgrades = 10;
            data.rebirthCount = 4;
            data.rebirth.coins = 10;
            data.rebirth.levels[(int)RebirthUpgrade.FishingNet] = 2;
            Weapons.Restore(new[] { Equipment(Type.Harpoon, 5, 0), Equipment(Type.FishingNet, 4, 1) });
            int resets = 0;
            save.RunReset += () => resets++;

            save.ResetRun(3);
            Assert.That(resets, Is.EqualTo(1));
            await new SaveManager(path).LoadAsync().AsTask();
            var persisted = JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(path));

            Assert.That(persisted.currentStage, Is.EqualTo(1));
            Assert.That(persisted.highestClearedStage, Is.Zero);
            Assert.That(persisted.fishLeft, Is.Null.Or.Empty);
            Assert.That(persisted.coins, Is.Zero);
            Assert.That(persisted.oxygenTankUpgrades, Is.Zero);
            Assert.That(persisted.rebirthCount, Is.EqualTo(5));
            Assert.That(persisted.rebirth.coins, Is.EqualTo(13));
            Assert.That(persisted.rebirth.levels[(int)RebirthUpgrade.FishingNet], Is.EqualTo(2));
            Assert.That(Weapons.Equipments.Count, Is.EqualTo(1));
            Assert.That(Weapons.Equipments[0], Is.TypeOf<Harpoon>());
            Assert.That(Weapons.Equipments[0].Level, Is.EqualTo(1));
        }

        [Test]
        public async Task FullResetAlsoClearsPermanentProgress() {
            save.SaveData.currentStage = 5;
            save.SaveData.rebirthCount = 3;
            save.SaveData.rebirth.coins = 9;
            save.SaveData.rebirth.levels[(int)RebirthUpgrade.VortexCannon] = 1;
            save.Save();

            save.ResetData();
            await save.LoadAsync().AsTask();

            Assert.That(save.SaveData.currentStage, Is.EqualTo(1));
            Assert.That(save.SaveData.rebirthCount, Is.Zero);
            Assert.That(save.SaveData.rebirth.coins, Is.Zero);
            Assert.That(save.SaveData.rebirth.levels, Is.All.Zero);
        }

        private static EquipmentSaveData Equipment(Type type, int level, int order) => new EquipmentSaveData {
            type = type,
            upgradeLevel = level,
            unlockOrder = order
        };
    }
}