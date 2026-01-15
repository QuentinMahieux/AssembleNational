using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopUpTheme : MonoBehaviour
{
    public TMP_Text nameTheme;
    public Image colorTheme;
    
    public ThemeData actualThemeData;
    
    public void NewTheme(ThemeData newTheme)
    {
        if (newTheme)
        {
            actualThemeData = newTheme;
            nameTheme.text = actualThemeData.name;
            colorTheme.color = actualThemeData.color;
            
            colorTheme.enabled = true;
            nameTheme.enabled = true;
        }
        else
        {
            colorTheme.enabled = false;
            nameTheme.enabled = false;
        }
        
    }
}
