using UnityEngine;
using UnityEngine.Pool;

namespace ObjectPooling
{
    public abstract class ObjectPoolManager : MonoBehaviour
    {
        [SerializeField] protected GameObject prefab;
        [SerializeField] protected int poolSize;
        public ObjectPool<GameObject> pool;

        protected void Awake()
        {
            pool = new ObjectPool<GameObject>(
                () => Instantiate(prefab, transform) // function untuk create object
                , OnGet // dipanggil saat function Get dijalankan
                , OnRelease // dipanggil saat function Release dijalankan
                , OnObjectDestroyed
                , true
                , 100
                , 10000
                );
        }

        protected void OnObjectDestroyed(GameObject obj)
        {
            Destroy(obj);
        }

        protected void OnRelease(GameObject obj)
        {
            obj.SetActive(false);
        }

        protected void OnGet(GameObject obj)
        {
            obj.SetActive(true);
        }

        protected void Start()
        {
            Prewarm();
        }

        protected void Prewarm()
        {
            var temp = new GameObject[poolSize];

            for (int i = 0; i < poolSize; i++)
            {
                temp[i] = pool.Get();
            }
            for (int i = 0; i < poolSize; i++)
            {
                pool.Release(temp[i]);
            }
        }
    }
}