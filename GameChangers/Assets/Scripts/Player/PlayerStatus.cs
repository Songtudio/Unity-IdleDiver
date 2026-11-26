using System.Collections.Generic;
using UnityEngine;

namespace Player {
    public class PlayerStatus {
        private List<Weapon.Weapon> equipments = new List<Weapon.Weapon>();
        
        private const float OxygenDecreaseTime = 1f;

        private float oxygenElapsedTime;
        private bool isInitialized = false;

        public float Oxygen { get; set; }
        public float OxygenDecreasement { get; set; }

        public void Initialize() {
            Oxygen = 100f;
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
    }
}