using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [Tooltip("Nombre exacto de la escena a cargar")]
    [SerializeField] private string sceneName;

    // Método para asignar en el evento OnClick() del botón
    public void ChangeScene()
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning("SceneChanger: No has escrito ningún nombre de escena en el Inspector.");
        }
    }

    // Sobrecarga opcional por si quieres pasar el nombre directamente desde el evento OnClick()
    public void ChangeSceneByName(string targetScene)
    {
        SceneManager.LoadScene(targetScene);
    }
}