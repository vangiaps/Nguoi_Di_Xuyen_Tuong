using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameUIController : MonoBehaviour
{
    public GameObject panelGameOver;
    public TMP_Text textResult;
    public TMP_Text textScore;
    public Button btChoiLai;
    public Button btThoat;

    public TMP_Text textCurrentScore;

    private void Start()
    {
        panelGameOver.SetActive(false);

        if (textCurrentScore != null)
            textCurrentScore.text = "Điểm: 0";

        btChoiLai.onClick.AddListener(ReplayGame);
        btThoat.onClick.AddListener(ExitToMenu);
    }

    public void ShowEndPanel(bool isWin, int score)
    {
        panelGameOver.SetActive(true);
        textResult.text = isWin ? "BẠN THẮNG!" : "BẠN THUA!";
        textScore.text = "Điểm: " + score.ToString();
    }

    public void UpdateCurrentScore(int score)
    {
        if (textCurrentScore != null)
            textCurrentScore.text = "Điểm: " + score.ToString();
    }

    void ReplayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ExitToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
