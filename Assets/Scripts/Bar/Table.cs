using UnityEngine;

public class Table : MonoBehaviour
{
    public bool isOccupied;
    public Transform seatTransform;
    public Transform customerTransform;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = isOccupied ? Color.red : Color.green;
        Gizmos.DrawWireSphere(transform.position, 1f);
        if (seatTransform != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(seatTransform.position, 0.3f);
        }
    }
}
