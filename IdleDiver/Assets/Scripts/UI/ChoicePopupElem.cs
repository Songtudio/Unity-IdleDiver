using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utility;
using Weapon;

public class ChoicePopupElem : MonoBehaviour {
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text weaponName;
    [SerializeField] private Button btn;

    private Action<WeaponBase> onSelected;
    private WeaponBase weapon;

    private void Awake() {
        btn.onClick.AddListener(OnClick);
    }

    private void OnDestroy() {
        btn.onClick.RemoveListener(OnClick);
    }

    public void SetData(WeaponBase weapon, Action<WeaponBase> onSelected) {
        this.weapon = weapon;
        this.onSelected = onSelected;
        icon.sprite = SpriteCacheHelper.Get(weapon.SpriteName);
        weaponName.text = weapon.DisplayName;
    }

    private void OnClick() {
        onSelected(weapon);
    }
}