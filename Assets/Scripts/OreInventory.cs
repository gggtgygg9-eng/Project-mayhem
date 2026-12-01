using UnityEngine;

/// <summary>
/// Prototype inventory for unprocessed ore carried to the grinder.
/// </summary>
public class OreInventory : MonoBehaviour
{
    public int OreCount { get; private set; }

    public void AddOre(int amount)
    {
        if (amount > 0) OreCount += amount;
    }

    public int TakeAllOre()
    {
        int amount = OreCount;
        OreCount = 0;
        return amount;
    }
}
