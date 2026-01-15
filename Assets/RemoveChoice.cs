using UnityEngine;

public class RemoveChoice : MonoBehaviour
{
    public void RemoveSelection()
    {
        SelectPlayer.instance.AfficheAssembleSelect(GameManager.instance.listPartiesInstance);
    }
}
