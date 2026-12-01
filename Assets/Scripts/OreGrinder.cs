using UnityEngine;

/// <summary>
/// Put a trigger collider on the grinder intake and attach this component.
/// When the player enters, their carried ore is converted into Scraps.
/// </summary>
public class OreGrinder : MonoBehaviour
{
    [SerializeField] private int scrapsPerOre = 5;

    private void OnTriggerEnter(Collider other)
    {
        OreInventory ore = other.GetComponentInParent<OreInventory>();
        ScrapsWallet wallet = other.GetComponentInParent<ScrapsWallet>();

        if (ore == null || wallet == null) return;

        int amount = ore.TakeAllOre();
        if (amount > 0)
            wallet.AddScraps(amount * scrapsPerOre);
    }
}
