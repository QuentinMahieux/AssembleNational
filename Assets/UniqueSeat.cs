using UnityEngine;

public class UniqueSeat : MonoBehaviour
{
    public int id;
    [Header("Ideologie")]
    public PartieDataInstance actualPartie;
    [Header("Original Deputé")]
    public Transform origineDepute;
    public GameObject actualDepute;

    [Header("Vote")]
    public GameObject voteObject;
    public GameObject unVoteObject;
    public GameObject dontVoteObject;
    public void SeatPlace(PartieDataInstance newPartie)
    {
        voteObject.SetActive(false);
        unVoteObject.SetActive(false);
        dontVoteObject.SetActive(false);
        
        actualPartie = newPartie;
        if (actualDepute)
        {
            Destroy(actualDepute);
            actualDepute = null;
        }
        actualDepute = Instantiate(actualPartie.listMembre[Random.Range(0,actualPartie.listMembre.Count)], origineDepute);
    }

    public void NewResultVote(VoteEnum vote)
    {
        voteObject.SetActive(false);
        unVoteObject.SetActive(false);
        dontVoteObject.SetActive(false);

        if (vote == VoteEnum.Vote)
        {
            voteObject.SetActive(true);
        }
        else if (vote == VoteEnum.UnVote)
        {
            unVoteObject.SetActive(true);
        }
        else if (vote == VoteEnum.DontVote)
        {
            dontVoteObject.SetActive(true);
        }
    }
}
