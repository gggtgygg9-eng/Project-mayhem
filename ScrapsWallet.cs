using UnityEngine;

/// <summary>
/// Local prototype currency. New players start with 100 Scraps.
/// For multiplayer, validate currency changes on a trusted server.
/// </summary>
public class ScrapsWallet : MonoBehaviour
{
    private const string SaveKey = "ProjectMayhem_Scraps";

    [SerializeField] private int startingScraps = 100;
    public int Balance { get; private set; }

    private void Awake()
    {
        Balance = PlayerPrefs.GetInt(SaveKey, startingScraps);
    }

    public void AddScraps(int amount)
    {
        if (amount <= 0) return;
        Balance += amount;
        Save();
    }

    public bool TrySpend(int amount)
    {
        if (amount <= 0 || Balance < amount) return false;

        Balance -= amount;
        Save();
        return true;
    }

    private void Save()
    {
        PlayerPrefs.SetInt(SaveKey, Balance);
        PlayerPrefs.Save();
    }
}
