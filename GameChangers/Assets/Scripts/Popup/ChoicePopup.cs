using System.Collections.Generic;
using System.Linq;
using Popup;
using UnityEngine;
using Weapon;

public class ChoicePopup : PopupHandler {
    public new class Result : PopupHandler.Result {
        public WeaponBase weapon;
    }

    [SerializeField] private List<ChoicePopupElem> elem = new List<ChoicePopupElem>();

    public override void SetData(Param param, int sortingOrder) {
        base.SetData(param, sortingOrder);

        var candidates = new List<WeaponBase> { new FishingNet(), new VortexCannon(), new ElectricShocker() };
        candidates.RemoveAll(weapon => WeaponManager.Instance.Equipments.Any(owned => owned.Type == weapon.Type));
        if (candidates.Count == 0) {
            Debug.LogError("ChoicePopup.SetData::there is no weapon to choice");
            RequestPopupClosing();
            return;
        }

        foreach (var item in elem) {
            item.gameObject.SetActive(candidates.Count > 0);
            if (candidates.Count == 0) continue;

            int index = Random.Range(0, candidates.Count);
            item.SetData(candidates[index], SelectWeapon);
            candidates.RemoveAt(index);
        }
    }

    private void SelectWeapon(WeaponBase weapon) {
        RequestPopupClosing(new Result { weapon = weapon });
    }
}