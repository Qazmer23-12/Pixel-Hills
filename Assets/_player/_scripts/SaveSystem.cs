using System;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class SaveSystem
{
    public const int SlotCount = 3;

    public static int CurrentSlot { get; private set; } = -1;

    private static SaveData current;

    public static SaveData Current
    {
        get
        {
            if (current == null) SelectSlot(0, true);
            return current;
        }
    }

    public static string GetPath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, $"save_slot_{slot}.json");
    }

    public static bool Exists(int slot)
    {
        return IsValidSlot(slot) && File.Exists(GetPath(slot));
    }

    public static SaveData Load(int slot)
    {
        if (!IsValidSlot(slot)) return null;

        string path = GetPath(slot);
        if (!File.Exists(path)) return null;

        try
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data == null) return null;

            data.slotId = slot;
            data.Normalize();
            return data;
        }
        catch (Exception e)
        {
            Debug.LogError($"SaveSystem: failed to read slot {slot}: {e.Message}");
            return null;
        }
    }

    public static SaveData CreateNew(int slot)
    {
        var data = new SaveData { slotId = slot };
        data.Normalize();
        Write(data);
        return data;
    }

    public static bool SelectSlot(int slot, bool createIfMissing = false)
    {
        if (!IsValidSlot(slot)) return false;

        SaveData data = Load(slot);
        if (data == null)
        {
            if (!createIfMissing) return false;
            data = CreateNew(slot);
        }

        current = data;
        CurrentSlot = slot;
        return true;
    }

    public static void SaveCurrent()
    {
        if (current != null) Write(current);
    }

    public static void Delete(int slot)
    {
        if (!IsValidSlot(slot)) return;

        string path = GetPath(slot);
        if (File.Exists(path)) File.Delete(path);

        if (slot == CurrentSlot)
        {
            current = null;
            CurrentSlot = -1;
        }
    }

    public static void RecordLevelResult(int level, int stars, int coins, float time)
    {
        if (level < 0 || level >= SaveData.LevelCount) return;

        SaveData data = Current;
        LevelRecord record = data.levels[level];

        record.completed = true;
        record.stars = Mathf.Max(record.stars, stars);
        record.coins = Mathf.Max(record.coins, coins);
        if (record.bestTime <= 0f || time < record.bestTime)
            record.bestTime = time;

        int nextLevel = Mathf.Min(level + 1, SaveData.LevelCount - 1);
        data.highestUnlockedLevel = Mathf.Max(data.highestUnlockedLevel, nextLevel);

        Write(data);
    }

    public static void AddPlayTime(float seconds)
    {
        if (current != null) current.totalPlayTime += seconds;
    }

    private static bool IsValidSlot(int slot)
    {
        return slot >= 0 && slot < SlotCount;
    }

    private static void Write(SaveData data)
    {
        try
        {
            data.savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

            string path = GetPath(data.slotId);
            string tempPath = path + ".tmp";

            File.WriteAllText(tempPath, JsonUtility.ToJson(data, true));

            if (File.Exists(path)) File.Replace(tempPath, path, null);
            else File.Move(tempPath, path);
        }
        catch (Exception e)
        {
            Debug.LogError($"SaveSystem: failed to write slot {data.slotId}: {e.Message}");
        }
    }
}