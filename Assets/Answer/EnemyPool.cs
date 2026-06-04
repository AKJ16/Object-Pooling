using ObjectPooling;
using UnityEngine;
using UnityEngine.Pool;

namespace Answer.Pooling
{
    public class EnemyPool : ObjectPoolManager
    {
        public GameObject SpawnEnemy(Vector3 position, Quaternion rotation)
        {
            GameObject enemy = pool.Get();

            enemy.transform.position = position;
            enemy.transform.rotation = rotation;

            return enemy;
        }

        public void ReturnEnemy(GameObject enemy)
        {
            pool.Release(enemy);
        }
    }
}

