using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class NavegacaoButao : MonoBehaviour
{
    [SerializeField] private Image imageCamera;
    [SerializeField] private Sprite spriteCamera;
    private bool marcacaoCorreta;
    private bool estaSelecionado;
    [SerializeField] private bool temViolacao;
    private bool jaMarcou;
    [SerializeField] private Toggle toggleCerto; 
    [SerializeField] private Toggle toggleErrado; 
  
    public void SpriteMudar(){
      if (jaMarcou) {
    if (marcacaoCorreta) {
        toggleCerto.isOn = true;
        toggleErrado.isOn = false;
    }
    else {
        toggleCerto.isOn = false;
        toggleErrado.isOn = true;
    }
}          
        imageCamera.sprite = spriteCamera;
        estaSelecionado = true;

    }
    private void OnEnable(){
        CameraToggle.OnToggleChanged += BotaoToggleMudou;
    }
    private void OnDisable(){
          CameraToggle.OnToggleChanged -= BotaoToggleMudou;
    }
    private void BotaoToggleMudou(bool estaCorreto,bool valor){
        if (!estaSelecionado)
            return;
        jaMarcou = true;
        Debug.Log("esta corredo o valor"+ estaCorreto+ "-"+ valor);
        if (estaCorreto){
            if(valor){
                marcacaoCorreta = true;


            }



        }
        else {
            if (valor){
                marcacaoCorreta = false;
            }
        }
    }
    public void SetEstaSelecionado(bool valor){
        estaSelecionado = valor;

    }
    public bool PlayerAcertou(){
        return marcacaoCorreta == !temViolacao;
    }
    
  
}
