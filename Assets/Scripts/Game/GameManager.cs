using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    [SerializeField] private float _timeToWaitBeforeExit;

    public void OnPlayerDied()
    {
        Invoke(nameof(EndGame), _timeToWaitBeforeExit);
    }

    public void EndGame()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
