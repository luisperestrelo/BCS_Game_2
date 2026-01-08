using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{
    [SerializeField] private Collider2D _headCollider;
    [SerializeField] private float _deathDelay = 2.0f;
    //private void OnTriggerEnter2D(Collider2D other)
    //{
    //    if (other.CompareTag("Ground"))
    //    {
    //        Debug.Log("hit my head and died");
    //    }
    //}

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            if (other.otherCollider == _headCollider)
            {
                Debug.Log("hit my head and died :(");
                FinishLine.TestingSomething();
                Invoke(nameof(ReloadScene), _deathDelay);
                
            }

        }
        
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
