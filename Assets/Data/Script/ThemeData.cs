using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ThemeData", menuName = "Data/ThemeData")]
public class ThemeData : ScriptableObject
{
    [field: SerializeField]public int id { get; private set; }
    [field: SerializeField]public string name { get; private set; }
    [field: SerializeField]public Sprite icon { get; private set; }
    
    [field: SerializeField]public ThemeData antagonisme { get; private set; }
    
    public ThemeDataInstance Instance()
    {
        return new ThemeDataInstance(this);
    }
}

[Serializable]
public class ThemeDataInstance
{
    public int id;
    public string name;
    public Sprite icon;
    public ThemeData antagonisme;
    public ThemeDataInstance(ThemeData data)
    {
        id = data.id;
        name = data.name;
        icon = data.icon;
        antagonisme = data.antagonisme;
    }
}
