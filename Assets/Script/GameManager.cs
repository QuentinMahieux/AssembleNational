using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    public List<PartieData> listParties;
    public List<PartieDataInstance> listPartiesInstance;
    
    [Header("Variable")]
    public PartieDataInstance partieSelect;

    public VoteData actualVote;
    void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
        else
        {
            Debug.Log("Duplicate GameManager");
            Destroy(this);
        }
        DontDestroyOnLoad(this);
    }

    void Start()
    {
        listPartiesInstance = new List<PartieDataInstance>();
        for (int i = 0; i < listParties.Count; i++)
        {
            listPartiesInstance.Add(listParties[i].Instance());
        }
        SelectPlayer.instance.AfficheAssembleSelect(listPartiesInstance);
    }
}
