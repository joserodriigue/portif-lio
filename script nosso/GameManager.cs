using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class GameManager : MonoBehaviour
   {
    public float salario = 0f;
    [SerializeField] private TextMeshProUGUI textoSalario;

    void Start()
    {
        salario = PlayerPrefs.GetFloat("Salario", 0);
        textoSalario.text = "Salário: " + salario.ToString("C");
    }

    public void AdicionarSalario(float valor)
    {
        salario += valor;
        textoSalario.text = "Salário: " + salario.ToString("C");
    }

    public void ComprarItem(float preco)
    {
        {
    if (salario >= preco)
    {
        salario -= preco;
        // Realizar a compra
    }
    else
    {
        // Mostrar mensagem de falta de dinheiro
    }
}
    }

    void OnApplicationQuit()
    {
        PlayerPrefs.SetFloat("Salario", salario);
    }
}