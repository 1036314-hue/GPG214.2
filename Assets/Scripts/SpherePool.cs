using UnityEngine;
using UnityEngine.Pool;

public class SpherePool : MonoBehaviour
{
    public GameObject spherePrefab;
    public int poolSize = 20;
    public bool collectionsCheck = true;
    public int maxPoolSize = 40;

    private ObjectPool<GameObject> spherePool;

    private void Awake()
    {
        spherePool = new ObjectPool<GameObject>(CreatePoolSphere, TakeSphereFromPool, ReturnSphereToPool, DestroySpherePool, collectionsCheck, poolSize, maxPoolSize);
    }

    private GameObject CreatePoolSphere()
    {
        return Instantiate(spherePrefab);
    }

    private void TakeSphereFromPool(GameObject sphere)
    {
        sphere.SetActive(true);
    }

    private void ReturnSphereToPool(GameObject sphere)
    {
        sphere.SetActive(false);
    }

    private void DestroySpherePool(GameObject sphere)
    {
        Destroy(sphere);
    }

    public GameObject GetSphere()
    {
        return spherePool.Get();
    }

    public void ReleaseSphere(GameObject sphere)
    {
        spherePool.Release(sphere);
    }
}
