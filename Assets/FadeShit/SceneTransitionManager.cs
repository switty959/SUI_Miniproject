using System.Collections;
using System.Collections.Generic;
using HurricaneVR.Framework.Core.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }
    }
    public HVRScreenFade fadeScreen;
   
    

    public void GoToSceneWithOutFade(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
    public void GoToScene(int sceneIndex)
    {
        StartCoroutine(GoToSceneRoutine(sceneIndex));
    }
    IEnumerator GoToSceneRoutine(int sceneIndex)
    {
        fadeScreen.Fade(1, 0.5f);
        yield return new WaitForSeconds(0.5f);

        //Launch new scene
        SceneManager.LoadScene(sceneIndex);
    }

    public void GoToSceneAsync(int sceneIndex)
    {
        StartCoroutine(GoToSceneAsyncRoutine(sceneIndex));
    }
    IEnumerator GoToSceneAsyncRoutine(int sceneIndex)
    {
        if(fadeScreen == null)
        {
            fadeScreen = GameObject.FindGameObjectWithTag("GlobalFade").GetComponent<HVRScreenFade>();
        }
        fadeScreen.Fade(1, 0.5f);
        //Launch new scene
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
        operation.allowSceneActivation = false;

        float timer = 0;
        while (timer <= 0.5f && !operation.isDone)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        operation.allowSceneActivation = true;
    }

    public void FadeToBlack_IN()
    {
        if(fadeScreen == null)
        {
            fadeScreen = GameObject.FindGameObjectWithTag("GlobalFade").GetComponent<HVRScreenFade>();
        }
        fadeScreen.Fade(0, 0.5f);

    }
    public void FadeToBlack_OUT()
    {
        if(fadeScreen == null)
        {
            fadeScreen = GameObject.FindGameObjectWithTag("GlobalFade").GetComponent<HVRScreenFade>();
        }
        fadeScreen.Fade(1, 0.5f);

    }
}
