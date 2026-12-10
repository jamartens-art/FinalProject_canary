using UnityEngine;
using UnityEngine.SceneManagement;
public class GoToScene : MonoBehaviour
{
    public string goToScene;

    public void LoadScene (){
        SceneManager.LoadScene(goToScene);
    }
}
