using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

public class MainMenu : MonoBehaviour
{
    private VisualElement _root;
    private VisualElement _transitionOverlay;

    private List<Character> _characters;

    void OnEnable()
    {

        _root = GetComponent<UIDocument>().rootVisualElement;
        var container = _root.Q<VisualElement>("container");
        _characters = Resources.LoadAll<Character>("Characters").ToList();
        GameManager.Instance.SetCharacter(_characters.FirstOrDefault());

        _characters.ForEach(character =>
        {
            Button button = new Button();
            Label label = new Label(character.Name);
            button.Add(label);
            button.AddToClassList("button");
            button.clicked += () => SetCharacter(character);
            container.Add(button);
        });
        
        //CreateTransition(_root);
    }

    void SetCharacter(Character character)
    {
        GameManager.Instance.SetCharacter(character);
        SceneManager.LoadScene("Scene1");
    }

    void CreateTransition(VisualElement _root)
    {
        // Create a full-screen overlay for the transition effect
        _transitionOverlay = new VisualElement();
        _transitionOverlay.style.position = Position.Absolute;
        _transitionOverlay.style.top = 0;
        _transitionOverlay.style.left = 0;
        _transitionOverlay.style.right = 0;
        _transitionOverlay.style.bottom = 0;
        _transitionOverlay.style.backgroundColor = new Color(0, 0, 0, 1); // Black, fully opaque
        _transitionOverlay.style.opacity = 0;
        _root.Add(_transitionOverlay);
    }


    private IEnumerator FadeOutAndLoadScene(string sceneName)
    {
        Debug.Log($"Fading out and loading scene: {sceneName}");
        float duration = 1f;
        float elapsed = 0f;
        _transitionOverlay.style.opacity = 0;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            _transitionOverlay.style.opacity = t;
            yield return null;
        }
        _transitionOverlay.style.opacity = 1;
        SceneManager.LoadScene(sceneName);
    }
}
