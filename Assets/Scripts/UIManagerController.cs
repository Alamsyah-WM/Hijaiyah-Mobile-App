
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManagerController : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject homePanel;
    public GameObject pelafalanPanel;

    void Start()
    {
        // Saat MainScene dibuka,
        // langsung tampilkan HomePanel.
        ShowPanel(homePanel);
    }

    // Mengatur perpindahan panel
    public void ShowPanel(GameObject panel)
    {
        HideAllPanel();

        if (panel != null)
        {
            panel.SetActive(true);
        }
    }

    // Menyembunyikan panel
    void HideAllPanel()
    {
        if (homePanel != null)
            homePanel.SetActive(false);

        if (pelafalanPanel != null)
            pelafalanPanel.SetActive(false);
    }

    // Tampilkan Home
    public void showHome()
    {
        ShowPanel(homePanel);
    }

    // Tampilkan Pelafalan
    public void showPelafalan()
    {
        ShowPanel(pelafalanPanel);
    }

    // PINDAH KE AR LEARNING SCENE
    public void OpenARLearningScene()
    {
        Debug.Log("Membuka AR Learning Scene");

        SceneManager.LoadScene("ARLearningScene");
    }
}
