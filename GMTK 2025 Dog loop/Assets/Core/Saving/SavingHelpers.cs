using System.IO;
using UnityEngine;

public static class SavingHelpers
{

    public static void SaveGame<T>(T Save, string Name) where T : SaveGame
    {
        string save = JsonUtility.ToJson(Save);
        File.WriteAllText(MakeSavePath(Name), save);
    }

    public static void SaveGameAsync<T>(T Save, string Name) where T : SaveGame
    {
        string save = JsonUtility.ToJson(Save);
        File.WriteAllText(MakeSavePath(Name), save);
    }


    public static T LoadGame<T>(string Name) where T : SaveGame, new()
    {
        string save = File.ReadAllText(MakeSavePath(Name));
        T loadedSave = JsonUtility.FromJson<T>(save);
        if (loadedSave == null) return new T();
        return loadedSave;
    }

    public static bool DoesSaveGameExist(string Name)
    {
        return File.Exists(MakeSavePath(Name));
    }

    private static string MakeSavePath(string Name)
    {
        string path = Application.persistentDataPath + "/SaveGames";
        Directory.CreateDirectory(path);
        path += "/" + Name + ".json";
        return path;
    }

}
