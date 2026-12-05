using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public class TextureMapSpawning : MonoBehaviour
{
    public Texture2D textureMap;

    public CubePool boxPool;
    public SpherePool spherePool;
    public CapsulePool capsulePool;

    [SerializeField]
    private float raycastHeight;
    [SerializeField]
    private float spawnY; //Y Position
    [SerializeField]
    private float spacing; //X Position

    private void Start()
    {
        SpawnBoxFromImage();
        SpawnSphereFromImage();
        SpawnCapsuleFromImage();
    }

    void SpawnBoxFromImage()
    {
        
        if(boxPool == null)
        {
            Debug.Log("No Box Prefab");
            return;
        }
        bool[,] occupiedPixels = new bool[textureMap.width, textureMap.height];
        int boxCount = 0;
        
        //Checking rows
        for(int y = 0; y < textureMap.height; y++)
        {
            //Check columns
            for(int x = 0; x < textureMap.width; x++)
            {
                if (CanSpawnBox(textureMap, x, y, occupiedPixels))
                {


                    SetOccupied(x, y, occupiedPixels);

                    Vector3 spawnPosition = new Vector3(x * spacing, raycastHeight, y * spacing) + transform.position;
                    GameObject boxPrefab = boxPool.GetCube();
                    if (Physics.Raycast(spawnPosition, Vector3.down, out RaycastHit hit, raycastHeight * 2))
                    {
                        spawnPosition.y = hit.point.y + boxPrefab.transform.localScale.y/2;
                    }

                    boxPrefab.transform.position = spawnPosition;
                    
                    

                    boxCount++;

                    Debug.Log("Boxes " + boxCount);
                }
            }
        }

    }

    void SpawnSphereFromImage()
    {
        if (spherePool == null)
        {
            Debug.Log("No Box Prefab");
            return;
        }
        bool[,] occupiedPixels = new bool[textureMap.width, textureMap.height];
        int sphereCount = 0;

        //Checking rows
        for (int y = 0; y < textureMap.height; y++)
        {
            //Check columns
            for (int x = 0; x < textureMap.width; x++)
            {
                if (CanSpawnSphere(textureMap, x, y, occupiedPixels))
                {


                    SetOccupied(x, y, occupiedPixels);

                    Vector3 spawnPosition = new Vector3(x * spacing, raycastHeight, y * spacing) + transform.position;
                    GameObject spherePrefab = spherePool.GetSphere();
                    if (Physics.Raycast(spawnPosition, Vector3.down, out RaycastHit hit, raycastHeight * 2))
                    {
                        spawnPosition.y = hit.point.y + spherePrefab.transform.localScale.y / 2;
                    }

                    spherePrefab.transform.position = spawnPosition;

                    sphereCount++;

                    Debug.Log("Sphere " + sphereCount);
                }
            }
        }

    }

    void SpawnCapsuleFromImage()
    {
        if (capsulePool == null)
        {
            Debug.Log("No Box Prefab");
            return;
        }
        bool[,] occupiedPixels = new bool[textureMap.width, textureMap.height];
        int capsuleCount = 0;

        //Checking rows
        for (int y = 0; y < textureMap.height; y++)
        {
            //Check columns
            for (int x = 0; x < textureMap.width; x++)
            {
                if (CanSpawnCapsule(textureMap, x, y, occupiedPixels))
                {


                    SetOccupied(x, y, occupiedPixels);

                    Vector3 spawnPosition = new Vector3(x * spacing, raycastHeight, y * spacing) + transform.position;
                    GameObject capsulePrefab = capsulePool.GetCapsule();
                    if (Physics.Raycast(spawnPosition, Vector3.down, out RaycastHit hit, raycastHeight * 2))
                    {
                        spawnPosition.y = hit.point.y + capsulePrefab.transform.localScale.y / 2;
                    }

                    capsulePrefab.transform.position = spawnPosition;

                    capsuleCount++;

                    Debug.Log("Capsule " + capsuleCount);
                }
            }
        }

    }

    bool CanSpawnBox(Texture2D texture, int startX, int startY, bool[,] occupied)
    {
        int redPixelCount = 0;

        for (int y = 0; y < 1; y++)
        {
            //Check columns
            for (int x = 0; x < 1; x++)
            {
                int pixelX = startX + x;
                int pixelY = startY + y;

                if (pixelX >= texture.width || pixelY >= texture.height)
                {
                    continue;
                }

                if (occupied[pixelX, pixelY])
                {
                    return false;
                }

                Color pixelColor = texture.GetPixel(pixelX, pixelY);
                if (IsRed(pixelColor))
                {
                    redPixelCount++;
                }
            }
        }
        return redPixelCount >= 1;
    }

    bool CanSpawnSphere(Texture2D texture, int startX, int startY, bool[,] occupied)
    {
        int greenPixelCount = 0;

        for (int y = 0; y < 1; y++)
        {
            //Check columns
            for (int x = 0; x < 1; x++)
            {
                int pixelX = startX + x;
                int pixelY = startY + y;

                if (pixelX >= texture.width || pixelY >= texture.height)
                {
                    continue;
                }

                if (occupied[pixelX, pixelY])
                {
                    return false;
                }

                Color pixelColor = texture.GetPixel(pixelX, pixelY);
                if (IsGreen(pixelColor))
                {
                    greenPixelCount++;
                }
            }
        }
        return greenPixelCount >= 1;
    }

    bool CanSpawnCapsule(Texture2D texture, int startX, int startY, bool[,] occupied)
    {
        int bluePixelCount = 0;

        for (int y = 0; y < 1; y++)
        {
            //Check columns
            for (int x = 0; x < 1; x++)
            {
                int pixelX = startX + x;
                int pixelY = startY + y;

                if (pixelX >= texture.width || pixelY >= texture.height)
                {
                    continue;
                }

                if (occupied[pixelX, pixelY])
                {
                    return false;
                }

                Color pixelColor = texture.GetPixel(pixelX, pixelY);
                if (IsBlue(pixelColor))
                {
                    bluePixelCount++;
                }
            }
        }
        return bluePixelCount >= 1;
    }

    bool SetOccupied(int startX, int startY, bool[,] occupied)
    {
        //Check rows
        for (int y = 0; y < textureMap.height; y++)
        {
            //Check columns
            for (int x = 0; x < textureMap.width; x++)
            {
                int pixelX = startX + x;
                int pixelY = startY + y;

                if(pixelX >= occupied.GetLength(0) || pixelY >= occupied.GetLength(1))
                {
                    continue;
                }
                occupied[pixelX, pixelY] = true;
            }
        }
        return false;
    }

    private bool IsRed(Color color)
    {
        return color.r > 0 && color.g < 1 && color.b < 1;
    }

    private bool IsGreen(Color color)
    {
        return color.g > 0 && color.r < 1 && color.b < 1;
    }

    private bool IsBlue(Color color)
    {
        return color.b > 0 && color.r < 1 && color.g < 1;
    }
}
