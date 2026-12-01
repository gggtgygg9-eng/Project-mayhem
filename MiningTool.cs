using UnityEngine;

/// <summary>
/// Add to the pickaxe root. Its head collider should detect ore deposits.
/// </summary>
public class MiningTool : MonoBehaviour
{
    [SerializeField] private int damagePerHit = 1;
    [SerializeField] private float minimumImpactSpeed = 1.0f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude < minimumImpactSpeed) return;

        OreDeposit deposit = collision.collider.GetComponentInParent<OreDeposit>();
        if (deposit != null)
            deposit.Mine(damagePerHit);
    }
}
