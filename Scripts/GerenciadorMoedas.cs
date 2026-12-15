
using UnityEngine;
using TMPro;

public class GerenciadorMoedas : MonoBehaviour
{
    public static GerenciadorMoedas instancia;

    public TMP_Text textoMoedas;

    private int quantidadeMoedas = 0;

    void Awake()
    {
        instancia = this;
    }

    public void AdicionarMoeda()
    {
        quantidadeMoedas++;
        textoMoedas.text = "Moedas: " + quantidadeMoedas;
    }
}
