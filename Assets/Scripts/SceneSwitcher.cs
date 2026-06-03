using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public void LoadSceneA()
    {
        SceneManager.LoadScene("SceneA");
    }
    
    public void LoadSceneB()
    {
        SceneManager.LoadScene("SceneB");
    }

    public void LoadSceneC()
    {
        SceneManager.LoadScene("SceneC");
    }
}
