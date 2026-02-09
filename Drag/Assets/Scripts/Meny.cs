using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Meny : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartDown()
    {
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

}
