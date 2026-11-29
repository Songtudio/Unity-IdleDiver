using UnityEngine;

namespace Fish {
    public static class FishInfo {
        public enum Species {
            Sardine, Mackerel, Tuna, Count
        }

        public static string GetPrefabName(Species species) {
            return species.ToString();
        }
    }
}