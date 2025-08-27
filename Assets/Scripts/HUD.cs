using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HUD : MonoBehaviour
{
    public TextMeshProUGUI score;
    public GameObject[] vidas;
    // Update is called once per frame
    void Update()
    {
        score.text = GameManager.Instance.AllPoints.ToString();
    }

    public void  ActualizarPuntos(int puntosTotales){
        score.text = puntosTotales.ToString();
    }

    public void DesactivarVida(int indice){
        vidas[indice].SetActive(false);
    }

    public void ActivarVida(int indice){
        vidas[indice].SetActive(true);
    }

}