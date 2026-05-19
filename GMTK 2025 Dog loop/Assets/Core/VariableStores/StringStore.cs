using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/StringStore", order = 3)]
public class StringStore : ScriptableObject
{
    [SerializeField]
    private string Value;

    public string GetValue() 
    {
        return Value;   
    }

    public void SetValue(string value) 
    {
        Value = value;
    }
}
