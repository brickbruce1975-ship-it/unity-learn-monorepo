using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 8: data-driven design with ScriptableObjects.
///
/// A Weapon is pure DATA (no behaviour), created once as an asset
/// (right-click in Project window ▸ Create ▸ OOP Practice ▸ Weapon) and
/// shared by every character that equips it. Change the asset, change every
/// sword in the game — the Unit 8 "Programming theory in action" pattern.
///
/// Encapsulation bonus: BonusDamage is read-only from code; edit it in the
/// Inspector on the asset.
/// </summary>
[CreateAssetMenu(menuName = "OOP Practice/Weapon", fileName = "New Weapon")]
public class Weapon : ScriptableObject
{
    [SerializeField] private string weaponName = "Training Sword";
    [SerializeField] private int bonusDamage = 5;
    [SerializeField] private float weight = 2f; // flavour stat for future systems

    public string WeaponName => weaponName;
    public int BonusDamage => bonusDamage;
    public float Weight => weight;
}
