using System.Linq.Expressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SavedRoomsLoader : MonoBehaviour
{

    [SerializeField] private GameObject ScrollBoxSlot;

    [SerializeField] private GameObject ButtonPrefab;

    [SerializeField] private StringStore RoomToLoad;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AvailableRooms = GetAvailableRoomSave();

        for (int i = 0; i < AvailableRooms.SavedRoomSavePaths.Count; i++)
        {
            string room = AvailableRooms.SavedRoomSavePaths[i];
            if (!SavingHelpers.DoesSaveGameExist(room))
            {
                AvailableRooms.SavedRoomSavePaths.RemoveAt(i);
                i--;
                continue;
            }

            GameObject button = Instantiate(ButtonPrefab, ScrollBoxSlot.transform);
            button.GetComponentInChildren<TextMeshProUGUI>().text = room;
            button.GetComponent<Button>().onClick.AddListener(() => 
            {
                SceneManager.LoadScene("CreateLevel");
                RoomToLoad.SetValue(room);

            });
        }
    }


    public static AvailableRoomSave GetAvailableRoomSave()
    {
        if (!SavingHelpers.DoesSaveGameExist(RoomSaveLocations))
        {
            AvailableRoomSave save = new AvailableRoomSave();
            SavingHelpers.SaveGame<AvailableRoomSave>(save, RoomSaveLocations);
            return save;
        }

        return SavingHelpers.LoadGame<AvailableRoomSave>(RoomSaveLocations);
    }

    public static string GetRoommSaveLocation()
    {
        return RoomSaveLocations;

    }

    public void SetupNewRoom()
    {
        RoomToLoad.SetValue(null);
    }

    private const string RoomSaveLocations = "RoomSaveLocations";

    private AvailableRoomSave AvailableRooms;

}
