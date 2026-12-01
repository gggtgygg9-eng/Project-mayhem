using UnityEngine;

/// <summary>
/// A simple mineable ore node. When depleted, it awards ore units.
/// </summary>
public class OreDeposit : MonoBehaviour
{
    [SerializeField] private int hitsToBreak = 5;
    [SerializeField] private int oreYield = 3;

    private int hitsRemaining;

    private void Awake()
    {
        hitsRemaining = Mathf.Max(1, hitsToBreak);
    }

    public void Mine(int damage)
    {
        if (damage <= 0 || hitsRemaining <= 0) return;

        hitsRemaining -= damage;
        if (hitsRemaining <= 0)
        {
            OreInventory inventory = FindFirstObjectByType<OreInventory>();
            if (inventory != null) inventory.AddOre(oreYield);
            Destroy(gameObject);
        }
    }
}
