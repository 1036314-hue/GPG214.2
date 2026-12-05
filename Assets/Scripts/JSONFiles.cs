using System.IO;
using UnityEngine;

public class JSONFiles : MonoBehaviour
{
    public PlayerStats saveData = new PlayerStats();
    public string playerJSONFileName = "Save.json";
    private string folderPath = Application.streamingAssetsPath;
    private string fullFilePath = string.Empty;


    

    private void Start()
    {
       fullFilePath = Path.Combine(folderPath, playerJSONFileName);
    }

    

    public void SaveJSON()
    {
            string jsonData = JsonUtility.ToJson(saveData);
            File.WriteAllText(fullFilePath, jsonData);
            Debug.LogError("Game Saved");
    }

    public void LoadJSON()
    {
        if(File.Exists(fullFilePath))
        {
            string jsonData = File.ReadAllText(fullFilePath);
            saveData = JsonUtility.FromJson<PlayerStats>(jsonData);
        }
        else
        {
            Debug.LogError("No Save Data Found");
        }
    }
}
