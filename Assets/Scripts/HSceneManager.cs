using UnityEngine;
using UnityEngine.SceneManagement;

public class HSceneManager : MonoBehaviour
{
    public string Current;

    public void Open(string scene)
    {
        if(scene != Current)
        {
            SceneManager.LoadScene(scene);
            Current = scene;
        }
    }

    private void Awake()
    {
        Current = SceneManager.GetActiveScene().name;
    }
}
