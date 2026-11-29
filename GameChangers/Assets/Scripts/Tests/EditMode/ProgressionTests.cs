using NUnit.Framework;
using Player;
using Weapon;
using Type = WeaponManager.WeaponType;

namespace GameChangers.Tests.EditMode {
    public sealed class ProgressionTests : BalanceFixture {
        private PlayerSaveData Data => SaveManager.Instance.SaveData;
        private PlayerStatus Status => PlayerStatus.Instance;
        private RebirthSaveData prevRebirth;
        private long prevCoins;
        private int prevCleared;
        private int prevOxygenLv;
        private float prevOxygen;
        private float prevReach;

        [SetUp]
        public void ResetProgress() {
            prevRebirth = Data.rebirth;
            prevCoins = Data.coins;
            prevCleared = Data.highestClearedStage;
            prevOxygenLv = Data.oxygenTankUpgrades;
            prevOxygen = Status.Oxygen;
            prevReach = Status.AttackReach;

            Data.rebirth = new RebirthSaveData();
            Data.coins = 0;
            Data.highestClearedStage = 0;
            Data.oxygenTankUpgrades = 0;
            Status.AttackReach = 2f;
        }

        [TearDown]
        public void RestoreProgress() {
            Data.rebirth = prevRebirth;
            Data.coins = prevCoins;
            Data.highestClearedStage = prevCleared;
            Data.oxygenTankUpgrades = prevOxygenLv;
            Status.Oxygen = prevOxygen;
            Status.AttackReach = prevReach;
        }

        [TestCase(0, 2, 13)]
        [TestCase(1, 2, 33)]
        [TestCase(2, 4, 110)]
        [TestCase(3, 3, 169)]
        public void UpgradeCostRoundsOnlyAfterApplyingLevelGrowth(int order, int level, long expected) {
            Assert.That(Weapons.GetUpgradeCost(order, level), Is.EqualTo(expected));
        }

        [TestCase(1, 39)]
        [TestCase(2, 78)]
        [TestCase(3, 156)]
        public void WeaponDamageUsesUnlockOrderAndLinearLevelGrowth(int order, int expected) {
            var net = Weapons.CreateWeapon(Type.FishingNet);
            net.Initialize(2, order);

            Assert.That(net.AttackDamage, Is.EqualTo(expected));
        }

        [Test]
        public void UpgradeSpendsCurrentPriceAndRejectsInsufficientCoins() {
            var harpoon = Weapons.Equipments[0];
            SaveManager.Instance.Coins = 9;

            Assert.That(Weapons.UpgradeWeapon(Type.Harpoon), Is.False);
            Assert.That(harpoon.Level, Is.EqualTo(1));
            Assert.That(SaveManager.Instance.Coins, Is.EqualTo(9));

            SaveManager.Instance.Coins = 10;
            Assert.That(Weapons.UpgradeWeapon(Type.Harpoon), Is.True);
            Assert.That(SaveManager.Instance.Coins, Is.Zero);
            Assert.That(harpoon.AttackDamage, Is.EqualTo(13));
            Assert.That(harpoon.UpgradeCost, Is.EqualTo(13));
        }

        [Test]
        public void UnlockPriceFollowsOwnedCountAndDisappearsAtCapacity() {
            Assert.That(Weapons.UnlockCost, Is.EqualTo(60));
            Weapons.AddWeapon(Weapons.CreateWeapon(Type.VortexCannon));
            Assert.That(Weapons.UnlockCost, Is.EqualTo(180));
            Weapons.AddWeapon(Weapons.CreateWeapon(Type.FishingNet));
            Assert.That(Weapons.UnlockCost, Is.EqualTo(420));
            Weapons.AddWeapon(Weapons.CreateWeapon(Type.ElectricShocker));
            Assert.That(Weapons.CanUnlock, Is.False);
            Assert.That(Weapons.UnlockCost, Is.Zero);
        }

        [TestCase(0, 0)]
        [TestCase(2, 0)]
        [TestCase(3, 3)]
        [TestCase(4, 5)]
        [TestCase(5, 8)]
        public void RebirthRewardUsesHighestClearedStage(int cleared, int pearls) {
            Data.highestClearedStage = cleared;
            Assert.That(RebirthManager.Instance.PendingReward, Is.EqualTo(pearls));
        }

        [TestCase(0, 2)]
        [TestCase(1, 4)]
        [TestCase(2, 6)]
        [TestCase(3, 0)]
        public void RebirthUpgradeCostUsesCurrentLevel(int level, int cost) {
            Data.rebirth.levels[(int)RebirthUpgrade.Harpoon] = level;
            Assert.That(RebirthManager.Instance.GetUpgradeCost(RebirthUpgrade.Harpoon), Is.EqualTo(cost));
        }

        [TestCase(0, 1)]
        [TestCase(3, 100)]
        public void RebirthUpgradeRejectsInsufficientPearlsAndMaxLevel(int level, int pearls) {
            Data.rebirth.levels[(int)RebirthUpgrade.Harpoon] = level;
            Data.rebirth.coins = pearls;

            Assert.That(RebirthManager.Instance.TryUpgrade(RebirthUpgrade.Harpoon), Is.False);
            Assert.That(RebirthManager.Instance.Pearls, Is.EqualTo(pearls));
            Assert.That(RebirthManager.Instance.GetLevel(RebirthUpgrade.Harpoon), Is.EqualTo(level));
        }

        [Test]
        public void HarpoonRebirthBonusChangesRangeCooldownAndPierceWithoutChangingDamage() {
            var harpoon = (Harpoon)Weapons.Equipments[0];
            Assert.That(harpoon.MaxHitCount, Is.EqualTo(1));
            Data.rebirth.levels[(int)RebirthUpgrade.Harpoon] = 3;

            Assert.That(harpoon.AttackRange, Is.EqualTo(2.9f).Within(.001f));
            Assert.That(harpoon.CooldownTime, Is.EqualTo(.7f).Within(.001f));
            Assert.That(harpoon.MaxHitCount, Is.EqualTo(4));
            Assert.That(harpoon.AttackDamage, Is.EqualTo(10));
        }

        [TestCase(Type.FishingNet, RebirthUpgrade.FishingNet, 2.9f, 4.8f, 5f)]
        [TestCase(Type.ElectricShocker, RebirthUpgrade.ElectricShocker, 2f, 4.8f, 4.4f)]
        [TestCase(Type.VortexCannon, RebirthUpgrade.VortexCannon, 2.9f, 6.4f, 15f)]
        public void AreaWeaponsUseTheirOwnRebirthBonus(Type type, RebirthUpgrade upgrade, float range, float radius, float cooldown) {
            Data.rebirth.levels[(int)upgrade] = 3;
            var weapon = Weapons.CreateWeapon(type);

            Assert.That(weapon.AttackRange, Is.EqualTo(range).Within(.001f));
            Assert.That(weapon.AttackRadius, Is.EqualTo(radius).Within(.001f));
            Assert.That(weapon.CooldownTime, Is.EqualTo(cooldown).Within(.001f));
        }

        [Test]
        public void OxygenUpgradeSpendsOldPriceAndStopsAtLevelThirty() {
            Data.oxygenTankUpgrades = 28;
            long price = Status.OxygenTankUpgradeCost;

            SaveManager.Instance.Coins = price - 1;
            Status.UpgradeOxygenTank();
            Assert.That(Status.OxygenTankLevel, Is.EqualTo(29));

            SaveManager.Instance.Coins = price + 100;
            Status.UpgradeOxygenTank();
            Status.UpgradeOxygenTank();
            Assert.That(Status.OxygenTankLevel, Is.EqualTo(30));
            Assert.That(Status.CanUpgradeOxygenTank, Is.False);
            Assert.That(Status.OxygenDecreasement, Is.EqualTo(.8f).Within(.001f));
            Assert.That(SaveManager.Instance.Coins, Is.EqualTo(100));
        }

        [Test]
        public void OxygenRefillClampsProgressAndUsesPermanentMaximum() {
            Data.rebirth.levels[(int)RebirthUpgrade.OxygenTank] = 3;
            Data.rebirth.levels[(int)RebirthUpgrade.MovementSpeed] = 2;

            Status.RefillOxygen(5f, .5f);
            Assert.That(Status.Oxygen, Is.EqualTo(90f).Within(.001f));
            Status.RefillOxygen(5f, 2f);
            Assert.That(Status.Oxygen, Is.EqualTo(175f).Within(.001f));
            Assert.That(Status.MoveSpeed, Is.EqualTo(6.5f).Within(.001f));
        }
    }
}