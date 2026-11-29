
using UnityEngine;
using UnityEngine.SceneManagement;

public class ARSceneNavigation : MonoBehaviour
{
    // Kembali ke MainScene
    public void BackToMainScene()
    {
        Debug.Log("Kembali ke Main Scene");

        SceneManager.LoadScene("MainScene");
    }
}
