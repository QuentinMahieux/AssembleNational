using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PartieData", menuName = "Data/PartieData")]
public class PartieData : ScriptableObject
{
    
    [field: SerializeField, Header("Information Visuelle")]public int id { get; private set; }
    [field: SerializeField]public string name { get; private set; }
    [field: SerializeField]public Color color { get; private set; }
    
    [field: SerializeField]public List<GameObject> listMembre { get; private set; }
    
    [field: SerializeField, Header("Size")] public int members { get; private set; }
    [field: SerializeField] public int popularity { get; private set; }
    [field: SerializeField, Header("Ideologie")] public List<Preference> listPreference { get; private set; }
    
    public PartieDataInstance Instance()
    {
        return new PartieDataInstance(this);
    }
}

[Serializable]
public class PartieDataInstance
{
    [Header("Information Visuelle")]
    public int id;
    public string name;
    public Color color;
    public List<GameObject> listMembre;
    [Header("Size")]
    public int members;
    public int popularity;
    [Header("Ideologie")]
    public List<Preference> listPreference;
    public PartieDataInstance(PartieData data)
    {
        id = data.id;
        name = data.name;
        color = data.color;
        listMembre = new List<GameObject>(data.listMembre);
        listPreference = new List<Preference>(data.listPreference);
        members = data.members;
        popularity = data.popularity;
    }
}

[Serializable]
public class Preference
{
    public ThemeData ThemeData;
    public int intencity;
}


