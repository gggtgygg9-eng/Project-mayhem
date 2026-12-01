using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Basic grip-to-pick-up interaction. Put this on a hand/controller object.
/// Assign GripAction and a trigger collider representing the hand's grab area.
/// </summary>
public class GripPickup : MonoBehaviour
{
    [SerializeField] private InputActionReference gripAction;
    [SerializeField] private Transform attachPoint;
    [SerializeField] private float grabRadius = 0.12f;
    [SerializeField] private LayerMask grabbableLayers = ~0;

    private Rigidbody heldBody;

    private void OnEnable()
    {
        if (gripAction != null) gripAction.action.Enable();
    }

    private void OnDisable()
    {
        if (gripAction != null) gripAction.action.Disable();
        Release();
    }

    private void Update()
    {
        if (gripAction == null) return;

        if (gripAction.action.WasPressedThisFrame())
            TryGrab();

        if (gripAction.action.WasReleasedThisFrame())
            Release();

        if (heldBody != null)
        {
            Transform target = attachPoint != null ? attachPoint : transform;
            heldBody.MovePosition(target.position);
            heldBody.MoveRotation(target.rotation);
        }
    }

    private void TryGrab()
    {
        if (heldBody != null) return;

        Collider[] hits = Physics.OverlapSphere(
            transform.position, grabRadius, grabbableLayers,
            QueryTriggerInteraction.Ignore);

        foreach (Collider hit in hits)
        {
            Rigidbody body = hit.attachedRigidbody;
            if (body == null || !body.CompareTag("Grabbable")) continue;

            heldBody = body;
            heldBody.isKinematic = true;
            return;
        }
    }

    private void Release()
    {
        if (heldBody == null) return;

        heldBody.isKinematic = false;
        heldBody = null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, grabRadius);
    }
}
