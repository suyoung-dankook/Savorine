using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LoginUIManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public TextMeshProUGUI messageText;

    [Header("Master Data (SO 배열)")]
    public RecipeData[] allRecipes;
    public AnimalData[] allAnimals;
    public FurnitureData[] allFurnitures;
    public IngredientData[] allIngredients;

    public void OnClickLogin()
    {
        StartCoroutine(LoginFlow());
    }

    public void OnClickRegister()
    {
        StartCoroutine(RegisterFlow());
    }

    private IEnumerator LoginFlow()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            messageText.text = "아이디와 비밀번호를 입력하세요.";
            yield break;
        }

        messageText.text = "로그인 중...";

        bool loginOk = false;
        string loginError = null;

        yield return StartCoroutine(SavorineApiClient.Instance.LoginCoroutine(
            username, password,
            (ok, err) =>
            {
                loginOk = ok;
                loginError = err;
            }));

        if (!loginOk)
        {
            messageText.text = "로그인 실패";
            yield break;
        }

        messageText.text = "게임 데이터 불러오는 중...";

        bool loadOk = false;
        string loadError = null;

        yield return StartCoroutine(SavorineApiClient.Instance.LoadGameCoroutine(
            allRecipes, allAnimals, allFurnitures, allIngredients,
            (ok, err) =>
            {
                loadOk = ok;
                loadError = err;
            }));

        if (!loadOk)
        {
            messageText.text = "데이터 로드 실패";
            yield break;
        }

        messageText.text = "완료!";

        SceneManager.LoadScene("1_Home");
    }

    private IEnumerator RegisterFlow()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            messageText.text = "아이디와 비밀번호를 입력하세요.";
            yield break;
        }

        messageText.text = "회원가입 중...";

        bool regOk = false;
        string regError = null;

        yield return StartCoroutine(SavorineApiClient.Instance.RegisterCoroutine(
            username, password,
            (ok, err) =>
            {
                regOk = ok;
                regError = err;
            }));

        if (!regOk)
        {
            messageText.text = "회원가입 실패";
        }
        else
        {
            messageText.text = "회원가입 성공! 이제 로그인하세요.";
        }
    }
}
