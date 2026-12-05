using UnityEngine;
using UnityEngine.Pool;

public class CapsulePool : MonoBehaviour
{
    public GameObject capsulePrefab;
    public int poolSize = 20;
    public bool collectionsCheck = true;
    public int maxPoolSize = 40;

    private ObjectPool<GameObject> capsulePool;

    private void Awake()
    {
        capsulePool = new ObjectPool<GameObject>(CreatePoolCapsule, TakeCapsuleFromPool, ReturnCapsuleToPool, DestroyCapsulePool, collectionsCheck, poolSize, maxPoolSize);
    }

    private GameObject CreatePoolCapsule()
    {
        return Instantiate(capsulePrefab);
    }

    private void TakeCapsuleFromPool(GameObject capsule)
    {
        capsule.SetActive(true);
    }

    private void ReturnCapsuleToPool(GameObject capsule)
    {
        capsule.SetActive(false);
    }

    private void DestroyCapsulePool(GameObject capsule)
    {
        Destroy(capsule);
    }

    public GameObject GetCapsule()
    {
        return capsulePool.Get();
    }

    public void ReleaseCapsule(GameObject capsule)
    {
        capsulePool.Release(capsule);
    }
}
