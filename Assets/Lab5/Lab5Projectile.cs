using UnityEngine;

namespace Comp396.Lab5
{
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public sealed class Lab5Projectile : MonoBehaviour
    {
        [SerializeField] private ParticleSystem enemyHitBurst;
        [SerializeField, Min(0.1f)] private float lifetime = 3f;

        private bool spent;

        public void Launch(Vector3 velocity, Collider[] shooterColliders)
        {
            var projectileCollider = GetComponent<SphereCollider>();
            foreach (Collider shooterCollider in shooterColliders)
            {
                Physics.IgnoreCollision(projectileCollider, shooterCollider);
            }

            GetComponent<Rigidbody>().linearVelocity = velocity;
            Destroy(gameObject, lifetime);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (spent)
            {
                return;
            }

            spent = true;
            if (collision.collider.CompareTag("Enemy"))
            {
                // Spawn the burst independently so it survives the enemy and projectile.
                Instantiate(enemyHitBurst, collision.GetContact(0).point, Quaternion.identity);
                Destroy(collision.collider.gameObject);
            }

            Destroy(gameObject);
        }
    }
}
