using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ScriptEnviar : MonoBehaviour
{
    [SerializeField] private UnityEvent onErrosNoRelatorio;
    [SerializeField] private UnityEvent onRelatorioEnviado;
     [SerializeField] private NavegacaoButao[] navegacaoButaos;
     public void EnviarRelatorio(){
        foreach(var navegacaoButao in navegacaoButaos) {
            if (!navegacaoButao.PlayerAcertou()) {
                onErrosNoRelatorio?.Invoke();
            }
        }

        onRelatorioEnviado?.Invoke();
    }
 } 

