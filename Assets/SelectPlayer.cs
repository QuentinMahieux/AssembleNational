using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectPlayer : MonoBehaviour
{
    public static SelectPlayer instance;
    
    public GameObject ANSelect;

    public TMP_Text partieName;

    
    void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
        else
        {
            Debug.Log("Duplicate Selectplayer");
            Destroy(this);
        }
    }

    public void AfficheAssembleSelect(List<PartieDataInstance> listParties)
    {
        partieName.text = "Choisir un partie";
        GameManager.instance.partieSelect = null;
        int index = 0;
        int indexPartie = 0;
        foreach (UniqueSelectPartie select in ANSelect.GetComponentsInChildren<UniqueSelectPartie>())
        {
            if (index >= listParties[indexPartie].members)
            {
                index = 0;
                indexPartie++;
            }
            select.NewMember(listParties[indexPartie]);
            index++;
        }
    }
    //Affiche uniquement le partie selecitonner
    public void AffichePartieSelect(PartieDataInstance partieSelect)
    {
        GameManager.instance.partieSelect = partieSelect;
            
        partieName.text = partieSelect.name;
        int index = 0;
        foreach (UniqueSelectPartie select in ANSelect.GetComponentsInChildren<UniqueSelectPartie>())
        {
            select.IsSelect(partieSelect);
            index++;
        }
    }
}
