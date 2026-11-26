using System.Collections.Generic;
using UnityEngine;

namespace Player {
    public class PlayerStatus {
        public static PlayerStatus Instance { get; } = new PlayerStatus();

        private List<Weapon.WeaponBase> equipments = new List<Weapon.WeaponBase>();
        
        private const float MaxOxygen = 100f;
        private const float OxygenDecreaseTime = 1f;

        private float oxygenElapsedTime;
        private bool isInitialized = false;

        public float Oxygen { get; set; } = MaxOxygen;
        public float OxygenDecreasement { get; set; } = 2f;
        public float MoveSpeed { get; set; } = 5f;
        public int AttackPower { get; set; } = 1;
        public float AttackReach { get; set; } = 2f;

        public void Initialize() {
            Oxygen = MaxOxygen;
            oxygenElapsedTime = 0f;
            isInitialized = true;
        }

        public void Update() {
            if (!isInitialized) return;

            oxygenElapsedTime += Time.deltaTime;
            while (oxygenElapsedTime >= OxygenDecreaseTime) {
                oxygenElapsedTime -= OxygenDecreaseTime;
                Oxygen = Mathf.Max(0f, Oxygen - OxygenDecreasement);
            }
        }

        public void RefillOxygen(float initialOxygen, float progress) {
            Oxygen = Mathf.Lerp(initialOxygen, MaxOxygen, progress);
            oxygenElapsedTime = 0f;
        }
    }
}