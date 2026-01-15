using System.Collections.Generic;
using UnityEngine;

public class SeatManager : MonoBehaviour
{
    public static SeatManager instance;
    public GameObject AN;
    
    [Header("Information")]
    public List<UniqueSeat> listActualMember = new List<UniqueSeat>();
    
    void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
        else
        {
            Debug.Log("Duplicate SeatManager");
            Destroy(this);
        }
    }
    public void NewAssemble(List<PartieDataInstance> listParties)
    {
        listActualMember.Clear();
        int index = 0;
        int indexPartie = 0;
        foreach (UniqueSeat seat in AN.GetComponentsInChildren<UniqueSeat>())
        {
            if (index >= listParties[indexPartie].members)
            {
                index = 0;
                indexPartie++;
            }
            seat.SeatPlace(listParties[indexPartie]);
            listActualMember.Add(seat);
            index++;
        }
    }

    public void NewResultVote(List<VoteFinal> results)
    {
        for (int i = 0; i < listActualMember.Count; i++)
        {
            for (int j = 0; j < results.Count; j++)
            {
                if (listActualMember[i].actualPartie.id == results[j].partie.id)
                {
                    listActualMember[i].NewResultVote(results[j].vote);
                }
            }
        }
    }
}
