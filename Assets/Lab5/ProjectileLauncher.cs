using UnityEngine;
using UnityEngine.InputSystem;

namespace Comp396.Lab5
{
    public sealed class ProjectileLauncher : MonoBehaviour
    {
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Lab5Projectile projectilePrefab;
        [SerializeField, Min(1f)] private float launchSpeed = 32f;

        private Collider[] playerColliders;

        private void Awake()
        {
            playerColliders = GetComponentsInChildren<Collider>();
        }

        private void Update()
        {
            if (Mouse.current?.leftButton.wasPressedThisFrame == true)
            {
                Fire();
            }
        }

        private void Fire()
        {
            // The camera points through the center of the crosshair.
            Transform aim = aimCamera.transform;
            var projectile = Instantiate(projectilePrefab, aim.position, aim.rotation);
            projectile.Launch(aim.forward * launchSpeed, playerColliders);
        }
    }
}
