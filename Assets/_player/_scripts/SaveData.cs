using System;
using UnityEngine;


[Serializable]
public class LevelRecord
{
    public bool completed;
    public int stars;          
    public int coins;          
    public float bestTime;     
}

[Serializable]
public class SaveData
{
    public const int LevelCount = 7;   

    public int slotId;
    public string savedAt;            
    public int highestUnlockedLevel;   
    public float totalPlayTime;        
    public LevelRecord[] levels = new LevelRecord[LevelCount];

    public SaveData()
    {
        Normalize();
    }

    public void Normalize()
    {
        if (levels == null) levels = new LevelRecord[LevelCount];
        if (levels.Length != LevelCount) Array.Resize(ref levels, LevelCount);

        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i] == null) levels[i] = new LevelRecord();
        }

        highestUnlockedLevel = Mathf.Clamp(highestUnlockedLevel, 0, LevelCount - 1);
    }

    public int TotalStars()
    {
        int sum = 0;
        foreach (var level in levels) sum += level.stars;
        return sum;
    }
}