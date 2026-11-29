using UnityEngine;

public class CanonBall : MonoBehaviour
{
    [SerializeField] private GameObjectEventChannel _goEvent;
    private bool _hitEnemy;

    private void OnCollisionEnter(Collision other)
    {
        if (!_hitEnemy && other.gameObject.CompareTag("Enemy"))
        {
            _hitEnemy = true;
            // Handlers use the enemy's position while it still exists.
            _goEvent.RaiseEvent(other.gameObject, GameObjectEventType.SpawnParticle);
            _goEvent.RaiseEvent(other.gameObject, GameObjectEventType.Death);
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
