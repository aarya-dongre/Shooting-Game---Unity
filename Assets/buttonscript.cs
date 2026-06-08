using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class buttonscript : MonoBehaviour
{
    public void LoadSceneAsyncButton()
    {
        StartCoroutine(LoadAsync());
    }

    IEnumerator LoadAsync()
    {
        AsyncOperation operation = 
            SceneManager.LoadSceneAsync("practicescene");

        while (!operation.isDone)
        {
            Debug.Log(operation.progress*100 + "%");
            yield return null;
        }
    }
}
