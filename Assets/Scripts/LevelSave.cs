using UnityEditor.Overlays;
using UnityEngine;

public class LevelSave : MonoBehaviour
{
    public void SaveLowestTime(float currentTime)
    {
        SaveData data = SaveSystem.LoadFromFile();
        if (data.lowestTime == -10f || currentTime < data.lowestTime)
        {
            data.lowestTime = currentTime;
            SaveSystem.SaveToFile(data);
        }
    }
}
