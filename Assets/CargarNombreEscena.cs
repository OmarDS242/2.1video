using UnityEngine;
using UnityEngine.SceneManagement;
public class CargarNombreEscena : MonoBehaviour
{
    public void CargarNombre (string NombreEscena)
    {
        SceneManager.LoadScene(NombreEscena);
    }

}