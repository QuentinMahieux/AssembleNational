using System;
using System.Collections.Generic;
using TMPro;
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

    [Header("Interface")]
    public GameObject popupVote;
    public TMP_Text resultText;
    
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

    void Start()
    {
        popupVote.SetActive(false);
        resultText.gameObject.SetActive(false);

    }

    public void PopUpVote(VoteData vote)
    {
        resultText.gameObject.SetActive(false);

        GameManager.instance.actualVote =  vote;
        popupVote.SetActive(true);
        PopUpVoteManager.instance.AffichePopUp(vote);
    }
    
    public void NewVote(List<PartieDataInstance> listActualPartie, VoteData vote, VoteEnum playerVote)
    {
        resulLastVote.Clear();
        for (int i = 0; i < listActualPartie.Count; i++)
        {
            VotePartie(listActualPartie[i], vote, playerVote);
        }
        index++;
        SeatManager.instance.NewResultVote(resulLastVote);
        EndVote();
    }

    private void EndVote()
    {
        int vote = 0;
        int unvote = 0;
        popupVote.SetActive(false);

        for (int i = 0; i < resulLastVote.Count; i++)
        {
            if (resulLastVote[i].vote == VoteEnum.Vote)
            {
                vote += resulLastVote[i].partie.members;
            }
            else if (resulLastVote[i].vote == VoteEnum.UnVote)
            {
                unvote += resulLastVote[i].partie.members;
            }
        }
        resultText.gameObject.SetActive(true);
        resultText.text = "Vote Pour: " + vote + "       Vote Contre: " +  unvote;
    }
    
    private void VotePartie(PartieDataInstance partie, VoteData vote, VoteEnum playerVote )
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

        if (partie.id == GameManager.instance.partieSelect.id)
        {
            resulLastVote[^1].vote = playerVote;
        }
        else
        {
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