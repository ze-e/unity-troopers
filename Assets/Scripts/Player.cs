using UnityEngine;

public class Player : MonoBehaviour
{
    public Character CharacterStats;
    private Destructible _destructible;

    private void Start()
    {
        CharacterStats = GameManager.Instance.Player1;
        _destructible = GetComponent<Destructible>();
        _destructible.SetMaxHealth(CharacterStats.Health);
        _destructible.ApplyDamage(-CharacterStats.Health);
        GetComponent<Animator>().runtimeAnimatorController = CharacterStats.Animator;
    }

    private void OnDestroy()
    {
        if (_destructible.IsDead)
        {
            GameManager.Instance.GoToMainMenu();
        }
    }
}
