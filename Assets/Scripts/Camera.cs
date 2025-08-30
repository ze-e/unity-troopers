using UnityEngine;

public class Camera : MonoBehaviour
{
    public Transform Target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(Target == null)
        {
            return;
        }

        transform.position = new Vector3(Target.transform.position.x, Target.transform.position.y, -10);
    }
}
