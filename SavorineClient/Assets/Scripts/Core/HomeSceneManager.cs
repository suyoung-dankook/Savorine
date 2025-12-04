using System.Collections;
using UnityEngine;

public class HomeSceneManager : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(AutoSaveOnEnterHome());
    }

    private IEnumerator AutoSaveOnEnterHome()
    {
        if (SavorineApiClient.Instance == null || GameContext.Instance == null)
        {
            yield break;
        }

        if (!SavorineApiClient.Instance.HasToken)
        {
            yield break;
        }

        bool ok = false;
        string err = null;

        yield return StartCoroutine(
            SavorineApiClient.Instance.SaveGameCoroutine(
                GameContext.Instance,
                (success, error) =>
                {
                    ok = success;
                    err = error;
                }));

        if (!ok)
        {
        }
        else
        {
        }
    }
}
