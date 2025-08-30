using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public class PlayFromFirstScene
{
    static PlayFromFirstScene()
    {
        EditorApplication.playModeStateChanged += LoadFirstSceneOnPlay;
    }

    private static void LoadFirstSceneOnPlay(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode)
        {
            // Prevent auto-saving of current scene when switching
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                string firstScenePath = EditorBuildSettings.scenes[0].path;
                EditorSceneManager.OpenScene(firstScenePath);
            }
            else
            {
                EditorApplication.isPlaying = false; // Cancel play if user cancels save
            }
        }
    }
}
