using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameObject Target;
    public float MovementSpeed = 2;
    public Animator Animator;
    void Start()
    {
        Animator = GetComponent<Animator>();
        Target = GameObject.FindGameObjectWithTag("Player");
        if (Target != null)
        {
            Animator.SetBool("running", true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Target == null)
        {

            Animator.SetBool("running", false);
            return;
        }
        
        transform.position = Vector2.MoveTowards(transform.position, Target.transform.position, MovementSpeed * Time.deltaTime);

        if(Target.transform.position.x > transform.position.x)
        {
            transform.localScale = new Vector2(-1, 1);
        }
        else
        {
            transform.localScale = new Vector2(1, 1);
        }
    }
}
