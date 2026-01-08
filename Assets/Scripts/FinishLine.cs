using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [SerializeField] private float _finishDelay = 2.0f;
    [SerializeField] ParticleSystem _celebrationEffect;
    private bool _hasFinished = false; // sinice I have two colliders, I don't want to trigger it twice, especially using coroutines


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || _hasFinished) return;

        _hasFinished = true;
        Debug.Log("You reached the finish line!");
        int numberOfScenes = SceneManager.sceneCountInBuildSettings;
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneIndex >= numberOfScenes)
        {
            Debug.Log("You finished the game");
            return;
        }

        HandleVictory(nextSceneIndex);

        //Doing Coroutine just to try something different than CrashDetector. Also so I don't have to change the sceneIndex variables
        //                                                                    to class fields

    }

    private void HandleVictory(int nextSceneIndex)
    {
        _celebrationEffect.Play();
        StartCoroutine(LoadNextScene(nextSceneIndex, _finishDelay));
    }


    private IEnumerator LoadNextScene(int nextSceneIndex, float finishDelay)
    {
        yield return new WaitForSeconds(finishDelay);
        SceneManager.LoadScene(nextSceneIndex);
    }

    public static void TestingSomething()
    {
        Debug.Log("Hi");

    }
}

