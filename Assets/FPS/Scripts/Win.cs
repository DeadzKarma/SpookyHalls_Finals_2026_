using UnityEngine;
using UnityEgine.SceneManagement;

public class PopUps : MonoBehaviour
{
  private string winSceneName = "You Win";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            sceneManager.LoadScene(You Win);
        }
    }
}
