using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StateOfTheGame : MonoBehaviour
{
    public enum GameState {Active,Complete}

    public GameState CurrentGameState {get;private set;}

    public static Action<GameState> OnStateChanged;

    public static int enemyKillCount; 

    

    void Start()
    {
        SetGameState(GameState.Active);
    }

    public void SetGameState(GameState newState)
    {
        if (newState == CurrentGameState) return;


        switch (newState)
        {
            
            case GameState.Active:
            //en el estado activo el script del spawner genera enemigos
            break;

            case GameState.Complete:
            //cuando cierta cantidad de enemigos sean derrotados se cambiara a completo
            //cambia de scene
            changeScene();
            break;
        }

        CurrentGameState = newState;
        OnStateChanged?.Invoke(newState);







    }
    
    public static void enemyKill()
    {
    
        enemyKillCount++;

        if (enemyKillCount >= 10)
        {
            
            changeScene();

        }


    }

    static void changeScene()
    {
        
        SceneManager.LoadScene("Habitacion");
        
    }
}
