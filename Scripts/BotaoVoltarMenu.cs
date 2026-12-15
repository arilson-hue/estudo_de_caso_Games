
using UnityEngine;
using UnityEngine.SceneManagement;

public class BotaoVoltarMenu : MonoBehaviour
{
    public void VoltarMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}
