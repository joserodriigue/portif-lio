using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ViolacaoUIController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI violacaoTexto;
     [SerializeField] private TextMeshProUGUI violacaoButton;
      [SerializeField] private Image imageViolacao;
    private int PapeladaIndex=0;

      public PapeladaSO[] papeladas;
    private void OnEnable()
    {
        PapeladaIndex = 0;
        violacaoTexto.text = papeladas[PapeladaIndex].violacao;
        imageViolacao.sprite =  papeladas[PapeladaIndex].itensProibido;
        violacaoButton.text = "proximo";
    }
    public void ProximaPaginas(){
        PapeladaIndex++;
        if(
            ( 
        PapeladaIndex + 1

            ) >= papeladas.Length
        ){
            violacaoButton.text = "fechar";
        }
        if(
            PapeladaIndex >= papeladas.Length
        ){
            gameObject.SetActive(false);
            return;
        }
    
    
        violacaoTexto.text = papeladas[PapeladaIndex].violacao;
        imageViolacao.sprite =  papeladas[PapeladaIndex].itensProibido;
    }    
   
}
