using NUnit.Framework;
using Player;
using UnityEditor;
using Weapon;

namespace GameChangers.Tests.EditMode {
    public abstract class BalanceFixture {
        protected WeaponManager Weapons => WeaponManager.Instance;

        private WeaponData prevWeapons;
        private UnlockData prevUnlocks;
        private RebirthData prevRebirth;
        private EquipmentSaveData[] prevEquipment;

        [SetUp]
        public void LoadBalance() {
            var weaponData = LoadAsset<WeaponData>("WeaponData");
            var unlockData = LoadAsset<UnlockData>("UnlockData");
            var rebirthData = LoadAsset<RebirthData>("RebirthData");

            prevWeapons = Weapons.WeaponData;
            prevUnlocks = Weapons.UnlockData;
            prevRebirth = RebirthManager.Instance.Data;
            prevEquipment = Weapons.Capture().ToArray();

            Weapons.Initialize(weaponData, unlockData);
            RebirthManager.Instance.Initialize(rebirthData);
            Weapons.Restore(null);
        }

        [TearDown]
        public void RestoreBalance() {
            if (prevEquipment == null) return;

            Weapons.Restore(prevEquipment);
            Weapons.Initialize(prevWeapons, prevUnlocks);
            RebirthManager.Instance.Initialize(prevRebirth);
        }

        private static T LoadAsset<T>(string name) where T : UnityEngine.Object {
            var asset = AssetDatabase.LoadAssetAtPath<T>($"Assets/Scriptable Objects/{name}.asset");
            Assert.That(asset, Is.Not.Null, name);
            return asset;
        }
    }
}