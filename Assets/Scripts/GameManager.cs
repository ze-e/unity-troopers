using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public Character Player1 {get; private set;}

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetCharacter(Character character ) {
        Player1 = character;
        Debug.Log($"Character set to: {character.Name}");
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("Start");
    }
}
