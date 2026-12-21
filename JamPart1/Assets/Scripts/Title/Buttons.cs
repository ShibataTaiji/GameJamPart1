using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    [SerializeField]
    private GameObject Ranking;
    [SerializeField]
    private GameObject Rule;

    public void OpenRule()
    {
        Rule.SetActive(true);
    }

    public void ExitRule()
    {
        Rule.SetActive(false);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("InGame");
    }

    public void OpenRank()
    {
        Ranking.SetActive(true);
    }

    public void ExitRank()
    {
        Ranking.SetActive(false);
    }

    public void Exit()
    {
        Application.Quit();
    }
}
