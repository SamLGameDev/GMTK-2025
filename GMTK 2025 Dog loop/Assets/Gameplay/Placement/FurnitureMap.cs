using System.Collections.Generic;
using Gameplay.Furniture;
using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/FurnitureMap", order = 4)]
public class FurnitureMap : ScriptableObject
{
    [SerializeField] private List<GameObject> FurnitureTypes;

    [SerializeField]
    private Dictionary<string, GameObject> FurnitureTypesMap = new Dictionary<string, GameObject>();

    private void OnValidate()
    {
        FurnitureTypesMap.Clear();
        foreach (var item in FurnitureTypes)
        {
            string PrefabName = item.GetComponent<RegisterFurniture>().furniture.name;
            FurnitureTypesMap.Add(PrefabName, item);
        }
    }

    public GameObject GetFurniturePrefab(string Type)
    {
        return FurnitureTypesMap[Type];
    }

}
