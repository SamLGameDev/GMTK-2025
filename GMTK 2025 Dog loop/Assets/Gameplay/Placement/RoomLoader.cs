using UnityEngine;

public class RoomLoader : MonoBehaviour
{
    [SerializeField] private StringStore RoomToLoad;
    [SerializeField] private FurnitureMap FurnnitureTypeMap;
    [SerializeField] private FurnitureSet Furniture;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RoomSave save = GetRoomSave();

        foreach (FurnitureSaveData item in save.Items)
        {
           GameObject furniture = Instantiate<GameObject>(FurnnitureTypeMap.GetFurniturePrefab(item.FurnitureType));
           furniture.transform.position = item.Position;
        }
    }

    public void SaveRoom()
    {
        RoomSave save = new RoomSave();
        foreach (var item in Furniture.RegisteredObjects)
        {
            save.Items.Add(new FurnitureSaveData(item.furniture.name, item.transform.position));
        }

        if (RoomToLoad.GetValue() == null)
        {

            string path;
            path = MakeRoomSaveName();
            SavingHelpers.SaveGame<RoomSave>(save, path);
            AvailableRoomSave saveLocations = SavingHelpers.LoadGame<AvailableRoomSave>(SavedRoomsLoader.GetRoommSaveLocation());
            saveLocations.SavedRoomSavePaths.Add(path);
            SavingHelpers.SaveGame(saveLocations, SavedRoomsLoader.GetRoommSaveLocation());
        }
        else
        {

            string path;
            path = RoomToLoad.GetValue();
            SavingHelpers.SaveGame<RoomSave>(save, path);

        }




    }


    private RoomSave GetRoomSave()
    {
        if (RoomToLoad.GetValue() == null) return new RoomSave();
        return SavingHelpers.LoadGame<RoomSave>(RoomToLoad.GetValue());
    }


    private string MakeRoomSaveName()
    {
        string ID;
        do
        {
            ID = Random.Range(0, 10000000).ToString();
        } while (SavingHelpers.DoesSaveGameExist("Room" + ID));
        return "Room" + ID;

    }
}
