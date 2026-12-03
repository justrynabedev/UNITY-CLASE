using UnityEngine;
using UnityEngine.SceneManagement;

public class KillZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        RestartIfPlayer(other.gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        RestartIfPlayer(collision.gameObject);
    }

    void RestartIfPlayer(GameObject other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player Killed!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
