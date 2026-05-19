using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[System.Serializable]
public class AvailableRoomSave : SaveGame
{
    public List<string> SavedRoomSavePaths = new List<string>();
}
