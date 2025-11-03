using UnityEngine;
using UnityEngine.UI; // Importe este namespace para trabalhar com elementos de UI

public class PainelController : MonoBehaviour
{
    public GameObject painelParaAbrir;   // Arraste o painel que você quer ATIVAR
    public GameObject painelParaFechar;  // Arraste o painel que você quer DESATIVAR (opcional)
    public Button botaoParaClicar;       // Arraste o botão que aciona a ação

    void Start()
    {
        // Garante que o painel que vai ser aberto esteja desativado no início
        if (painelParaAbrir != null)
        {
            painelParaAbrir.SetActive(false);
        }

        // Adiciona o listener ao botão para chamar a função quando for clicado
        if (botaoParaClicar != null)
        {
            botaoParaClicar.onClick.AddListener(AbrirEFecharPaineis);
        }
    }

    // Função que será chamada quando o botão for clicado
    public void AbrirEFecharPaineis()
    {
        // 1. Ativa o painel que você quer abrir
        if (painelParaAbrir != null)
        {
            painelParaAbrir.SetActive(true);
        }
        else
        {
            Debug.LogWarning("O painel para abrir não foi atribuído no Inspector!");
        }

        // 2. Desativa o painel que você quer fechar (se houver um atribuído)
        if (painelParaFechar != null)
        {
            painelParaFechar.SetActive(false);
        }
    }

    // Opcional: Função para fechar APENAS o painelParaAbrir (útil para botões "X" dentro do próprio painel)
    public void FecharPainelAberto()
    {
        if (painelParaAbrir != null && painelParaAbrir.activeSelf) // Verifica se o painel está ativo para fechar
        {
            painelParaAbrir.SetActive(false);
        }
    }
}