using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct FurnitureSaveData
{
    public string FurnitureType;
    public Vector3 Position;

    public FurnitureSaveData(string Type, Vector3 Pos)
    {
        FurnitureType = Type;
        Position = Pos;
    }
}

[System.Serializable]
public class RoomSave : SaveGame
{
    public List<FurnitureSaveData> Items = new List<FurnitureSaveData>();
}
