using System;
using System.Collections.Generic;
using UnityEngine;

public class VoteManager : MonoBehaviour
{
    public static VoteManager instance;
    [Header("Vote")]
    public List<VoteData> listAllVote = new List<VoteData>();
    public int index;
    [Range(-100, 100)] public int minUnVote = -37;
    [Range(-100, 100)] public int minVote = 37;
    
    public List<VoteFinal> resulLastVote = new List<VoteFinal>();
    
    [Header("Vote Consequence")]
    public 
    
    
    void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
        else
        {
            Debug.Log("Duplicate VoteManager");
            Destroy(this);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            NewVote(GameManager.instance.listPartiesInstance, listAllVote[index]);
        }
    }
    
    private void NewVote(List<PartieDataInstance> listActualPartie, VoteData vote)
    {
        resulLastVote.Clear();
        for (int i = 0; i < listActualPartie.Count; i++)
        {
            VotePartie(listActualPartie[i], vote);
        }
        index++;
        SeatManager.instance.NewResultVote(resulLastVote);
    }

    private void VotePartie(PartieDataInstance partie, VoteData vote)
    {
        int chancevote = 0;
        for (int i = 0; i < vote.listTheme.Count; i++)
        {
            for (int j = 0; j < partie.listPreference.Count; j++)
            {
                if (vote.listTheme[i].id == partie.listPreference[j].ThemeData.id)
                {
                    chancevote += partie.listPreference[j].intencity;
                }
                else if (vote.listTheme[i].id == partie.listPreference[j].ThemeData.antagonisme.id)
                {
                    chancevote += partie.listPreference[j].ThemeData.antagonisme.id;
                }
            }
        }
        //Regarde les resultat du vote
        resulLastVote.Add(new VoteFinal());
        resulLastVote[^1].partie =  partie;
        if (chancevote < minUnVote)
        {
            resulLastVote[^1].vote = VoteEnum.UnVote;
        }
        else if (chancevote > minVote)
        {
            resulLastVote[^1].vote = VoteEnum.Vote;
        }
        else
        {
            resulLastVote[^1].vote = VoteEnum.DontVote;
        }
        Debug.Log("Chance de Vote " + partie.name + " " + vote.name + " " + chancevote +"% Vote Final: " +  resulLastVote[^1].vote);
    }
}

[Serializable]
public class VoteFinal
{
    public VoteEnum vote;
    public PartieDataInstance partie;
    
}

public enum VoteEnum
{
    UnVote,
    DontVote,
    Vote
}