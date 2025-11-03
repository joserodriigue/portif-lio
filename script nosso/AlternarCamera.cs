using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlternaCamera : MonoBehaviour
{
    public Camera cameraPrincipal;
    public Camera cameraSecundaria;

    void Start()
    {
        // Certifique-se de que apenas a câmera principal esteja ativa no início
        if (cameraPrincipal != null)
        {
            cameraPrincipal.gameObject.SetActive(true);
        }
        if (cameraSecundaria != null)
        {
            cameraSecundaria.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Detecta a pressão de uma tecla (por exemplo, a tecla "C")
        if (Input.GetKeyDown(KeyCode.C))
        {
            // Chama a função para alternar as câmeras
            TrocarCameras();
        }
    }

    void TrocarCameras()
    {
        // Verifica se as câmeras estão atribuídas
        if (cameraPrincipal != null && cameraSecundaria != null)
        {
            // Inverte o estado de ativação das câmeras
            cameraPrincipal.gameObject.SetActive(!cameraPrincipal.gameObject.activeSelf);
            cameraSecundaria.gameObject.SetActive(!cameraSecundaria.gameObject.activeSelf);
        }
        else
        {
            Debug.LogError("Por favor, atribua as câmeras nos slots do Inspector.");
        }
    }
}
