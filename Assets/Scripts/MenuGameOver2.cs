using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class MenuGameOver2 : MonoBehaviour
{
    public void Reset(){
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    public void Inicial(string name){
        Time.timeScale = 1f;
        SceneManager.LoadScene(name);
    }

    public void Exit(){
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }
}
