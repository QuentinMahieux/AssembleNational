using UnityEngine;
using UnityEngine.UI;

public class UniqueSelectPartie : MonoBehaviour
{

    public Image picto;
    
    [Header("Information")]
    public PartieDataInstance actualPartie;

    public void NewMember(PartieDataInstance newPartie)
    {
        actualPartie = newPartie;
        picto.color = actualPartie.color;
    }
    //Vérifit que se membre face partie du partie chosie ou non
    public void IsSelect(PartieDataInstance partieSelect)
    {
        if (partieSelect.id != actualPartie.id)
        {
            picto.color = Color.gray;
        }
        else
        {
            picto.color = actualPartie.color;
        }
    }

    //Si cliquer envoie l'information que se partie et chosit
    public void PartieSelect()
    {
        SelectPlayer.instance.AffichePartieSelect(actualPartie);
    }
    
}
