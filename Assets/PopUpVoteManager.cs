using UnityEngine;

public class PopUpVoteManager : MonoBehaviour
{
    public static PopUpVoteManager instance;
    
    public GameObject popupVote;
    
    void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
        else
        {
            Debug.Log("Duplicate PopUpVoteManager");
            Destroy(this);
        }
    }

    public void AffichePopUp(VoteData voteData)
    {
        int index = 0;
        foreach (PopUpTheme theme in popupVote.GetComponentsInChildren<PopUpTheme>())
        {
            if (voteData.listTheme.Count > index)
            {
                theme.NewTheme(voteData.listTheme[index]);
            }
            else
            {
                theme.NewTheme(null);
            }
            index++;
        }
    }
}
