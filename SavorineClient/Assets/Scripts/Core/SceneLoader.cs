using UnityEngine;
using UnityEngine.SceneManagement;

public enum SceneType
{
    Boot,
    Home,
    Puzzle,
    Cooking,
    Room
}

public class SceneLoader : MonoBehaviour
{
    public void LoadLogin()
    {
        SceneManager.LoadScene("0_Login");
    }

    public void LoadHome()
    {
        SceneManager.LoadScene("1_Home");
    }

    public void LoadPuzzle()
    {
        SceneManager.LoadScene("2_Puzzle");
    }

    public void LoadCooking()
    {
        SceneManager.LoadScene("3_Cooking");
    }

    public void LoadRoom()
    {
        SceneManager.LoadScene("4_Room");
    }
}
