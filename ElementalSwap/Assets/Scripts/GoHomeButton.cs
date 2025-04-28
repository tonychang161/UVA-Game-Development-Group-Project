using UnityEngine;
using UnityEngine.SceneManagement;

public class GoHomeButton : MonoBehaviour
{
    public void GoToMainMenu()  
    {
        SceneManager.LoadScene(0);
    }
}
