using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "VoteData", menuName = "Data/VoteData")]
public class VoteData : ScriptableObject
{
    public string name;
    public List<ThemeData> listTheme = new List<ThemeData>();
}
