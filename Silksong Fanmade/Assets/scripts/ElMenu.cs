using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ElMenu : MonoBehaviour
{
   public void OnPlayButtom()
    {
        
        SceneManager.LoadScene("Lobby");

    }

    public void OnQUITButtom()
    {
        
        Application.Quit();

    }
}
