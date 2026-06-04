using ObjectPooling;
using UnityEngine;
using UnityEngine.Pool;

namespace Answer.Pooling
{
    public class ProjectilePool : ObjectPoolManager
    {
        public GameObject SpawnProjectile(Vector3 position, Quaternion rotation)
        {
            GameObject projectile = pool.Get();

            projectile.transform.position = position;
            projectile.transform.rotation = rotation;

            return projectile;
        }

        public void ReturnProjectiles(GameObject projectile)
        {
            pool.Release(projectile);
        }
    }
}

