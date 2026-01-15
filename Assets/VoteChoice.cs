using UnityEngine;

public class VoteChoice : MonoBehaviour
{
    public void Vote()
    {
        VoteManager.instance.NewVote(GameManager.instance.listPartiesInstance, GameManager.instance.actualVote, VoteEnum.Vote);
    }

    public void UnVote()
    {
        VoteManager.instance.NewVote(GameManager.instance.listPartiesInstance, GameManager.instance.actualVote, VoteEnum.UnVote);

    }
}
