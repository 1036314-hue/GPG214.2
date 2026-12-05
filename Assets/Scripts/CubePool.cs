using UnityEngine;
using UnityEngine.Pool;

public class CubePool : MonoBehaviour
{
    public GameObject cubePrefab;
    public int poolSize = 20;
    public bool collectionsCheck = true;
    public int maxPoolSize = 40;

    private ObjectPool<GameObject> cubePool;

    private void Awake()
    {
        cubePool = new ObjectPool<GameObject>(CreatePoolCube, TakeCubeFromPool, ReturnCubeToPool, DestroyCubePool, collectionsCheck, poolSize, maxPoolSize);
    }

    private GameObject CreatePoolCube()
    {
        return Instantiate(cubePrefab);
    }

    private void TakeCubeFromPool(GameObject cube)
    {
        cube.SetActive(true);
    }

    private void ReturnCubeToPool(GameObject cube)
    {
        cube.SetActive(false);
    }

    private void DestroyCubePool(GameObject cube)
    {
        Destroy(cube);
    }

    public GameObject GetCube()
    {
        return cubePool.Get();
    }

    public void ReleaseCube(GameObject cube)
    {
        cubePool.Release(cube);
    }
}
