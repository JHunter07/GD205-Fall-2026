using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement; // add screen management stuff
public class ChangeScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SceneChange(int sceneNumber)
    {
        SceneManager.LoadScene(sceneNumber);
    }
}
