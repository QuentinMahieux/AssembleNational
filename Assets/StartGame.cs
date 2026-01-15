using System;
using UnityEngine;

public class StartGame : MonoBehaviour
{
    public GameObject selectScreen;
    public GameObject GameScreen;

    private void Start()
    {
        selectScreen.gameObject.SetActive(true);
        GameScreen.gameObject.SetActive(false);
    }

    public void StartingGame()
    {
        if (GameManager.instance.partieSelect.members != 0)
        {
            selectScreen.gameObject.SetActive(false);
            GameScreen.gameObject.SetActive(true);
            
            SeatManager.instance.NewAssemble(GameManager.instance.listPartiesInstance);
            VoteManager.instance.PopUpVote(VoteManager.instance.listAllVote[VoteManager.instance.index]);

        }
    }
}
