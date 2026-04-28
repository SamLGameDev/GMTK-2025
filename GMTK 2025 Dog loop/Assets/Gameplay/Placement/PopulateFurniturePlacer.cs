using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PopulateFurniturePlacer : MonoBehaviour
{

    [SerializeField] private GameObjectSet UnlockedFurniture;
    [SerializeField] private GameObject UIContents;
    [SerializeField] private GameObject FurnitureButtonPrefab;

    [SerializeField]
    SelectedObjectMover Mover;

    [SerializeField] private InputController IC;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var item in UnlockedFurniture.RegisteredObjects)
        {
            GameObject itemSpawner = Instantiate(FurnitureButtonPrefab, UIContents.transform);
            itemSpawner.GetComponentInChildren<TextMeshProUGUI>().text = item.name;
            itemSpawner.GetComponentInChildren<Image>().sprite = item.GetComponent<SpriteRenderer>().sprite;
            Button button = itemSpawner.GetComponentInChildren<Button>();
            button.onClick.AddListener(() =>
            {
                GameObject newItem = Instantiate(item);
                newItem.transform.position = IC.TouchWorldPos;
                newItem.layer = 2;
                Mover.StartMovingObject();
            });
            
        }
    }
}
