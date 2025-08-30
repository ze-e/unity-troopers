using UnityEngine;

[CreateAssetMenu(fileName ="Character", menuName ="Characters", order =1)]
public class Character : ScriptableObject
{
    [Header("Character Info")]
    public string Name;
    public string Description;
    [Header("Character Stats")]
    public float MovementSpeed = 1;
    public float Health = 5;
    public float Cooldown = 1;
    [Header("Character Visual")]
    public RuntimeAnimatorController Animator;

}
