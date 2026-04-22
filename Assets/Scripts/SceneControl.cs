using UnityEngine;
using UnityEngine.SceneManagement;



public class SceneControl : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Notes
    public void loadARScene()
    {

        // load ar scene
        SceneManager.LoadScene("ARScene");



    }

    public void loadCreditScene()
    {

        // load credit scene
        SceneManager.LoadScene("CreditScene");

    }

    public void loadMenuScene()
    {
        SceneManager.LoadScene("MenuScene");
    }
    
    public void loadThisScene(string sceneName)
    {
        SceneManager.LoadScene("sceneName");

    }
}
