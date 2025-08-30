using UnityEngine;

public class TriggerZone2D : MonoBehaviour
{
    public enum ZoneKind { Tail, Stomp, Charge }
    public ZoneKind Kind;
    public Brain Brain;  // assign in Inspector (or auto-find in Reset)

    private void Reset()
    {
        // Auto-wire to the closest Brain on parent
        if (Brain == null) Brain = GetComponentInParent<Brain>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        switch (Kind)
        {
            case ZoneKind.Tail:
                Brain.TailgunTrigger();
                break;
            case ZoneKind.Stomp:
                Brain.StompTrigger();
                break;
            case ZoneKind.Charge:
                Brain.ChargeTrigger(other.gameObject);
                break;
        }
    }

}
