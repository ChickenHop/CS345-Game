using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public bool isMainMenu = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (isMainMenu)
        {
            Cursor.lockState = CursorLockMode.None;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void toGameScene()
    {
        SceneManager.LoadScene("CollegeStage");
    }

    public void closeGame()
    {
        Application.Quit();
    }
}
    


