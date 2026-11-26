using System.Collections.Generic;
using UnityEngine;

namespace Player {
    public class PlayerStatus {
        public static PlayerStatus Instance { get; } = new PlayerStatus();

        private List<Weapon.Weapon> equipments = new List<Weapon.Weapon>();
        
        private const float MaxOxygen = 100f;
        private const float OxygenDecreaseTime = 1f;

        private float oxygenElapsedTime;
        private bool isInitialized = false;

        public float Oxygen { get; set; }
        public float OxygenDecreasement { get; set; }
        public float MoveSpeed { get; set; } = 5f;
        public int AttackPower { get; set; } = 1;
        public float AttackReach { get; set; } = 2f;

        public void Initialize() {
            Oxygen = MaxOxygen;
            OxygenDecreasement = 1f;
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