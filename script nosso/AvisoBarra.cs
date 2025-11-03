using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;


public class AvisoScript : MonoBehaviour
    {
    
        public int avisoQuantidade;
        public Image avisoBarra;

        [Space(10)]
        [Header("Eventos")]
        public UnityEvent OnJogadorPerdeu;


    public void AumentoAviso(int valor ){
        avisoQuantidade += valor;
        if(avisoQuantidade > 100){
            avisoQuantidade = 100;
        } 
        AutalizarBarra(avisoQuantidade);
        

    }
    public void AutalizarBarra(int valor){
        float porcetagem =valor / 100.0f;
        avisoBarra.fillAmount = porcetagem;

        if(valor >= 100.0f){
            OnJogadorPerdeu?.Invoke();
        }
        
    }
 public void DiminuirAviso(int valor ){
        avisoQuantidade -= valor; 
         if(avisoQuantidade < 0){
            avisoQuantidade = 0;
        } 
        AutalizarBarra(avisoQuantidade);
 }
   public int GetAvisoQuatidade(){
    return avisoQuantidade;
   }
    
   
}
