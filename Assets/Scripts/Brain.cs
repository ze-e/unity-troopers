using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
public class Brain : MonoBehaviour
{
    private float _MaxTransitionTime = 3;
    private float _timeTilTransition = 3;
    private Animator _animator;
    public Gun StompGun;
    public Gun TailGun;
    public Collider2D ChargeCollider;

    private Rigidbody2D _rb;
    private string _currentState = "Idle";
    private List<string> _states = new()
    {
        "isWalking",
        "Idle",
    };

    [Header("Walking Settings")]
    public float WalkSpeed = 3f;
    public float WalkRadius = 10f; // how far Brain can wander

    private Vector2 _walkTarget;

    [Header("Triggers")]
    public Collider2D TailCollider;
    public Collider2D StompCollider;


    void Start()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        _timeTilTransition -= Time.deltaTime;
        if (_timeTilTransition <= 0)
        {
            _timeTilTransition = _MaxTransitionTime;
            string nextState = _states[Random.Range(0, _states.Count)];
            _currentState = nextState;
            _animator.SetTrigger(nextState);

            if (_currentState == "isWalking")
            {
                StartWalking();
            }
        }

        if (_currentState == "isWalking")
        {
            WalkTowardsTarget();
        }

        else if (_currentState == "charging")
        {
            WalkTowardsTarget(2f); // double speed
        }
    }

    private void WalkTowardsTarget(float speedMultiplier = 1f)
    {
        Vector2 pos = transform.position;
        Vector2 dir = (_walkTarget - pos).normalized;
        _rb.MovePosition(pos + dir * WalkSpeed * speedMultiplier * Time.deltaTime);

        // stop walking if close to target
        if (Vector2.Distance(pos, _walkTarget) < 0.2f)
        {
            _currentState = "Idle";
            _animator.SetTrigger("Idle");
        }
    }


    public void StartWalking()
    {
        // try multiple random points until we find one without colliders
        for (int i = 0; i < 10; i++)
        {
            Vector2 randomPoint = (Vector2)transform.position + Random.insideUnitCircle * WalkRadius;

            // check if point has any colliders
            Collider2D hit = Physics2D.OverlapCircle(randomPoint, 0.5f);
            if (hit == null)
            {
                _walkTarget = randomPoint;
                return;
            }
        }
    }

    public void TailgunTrigger()
    {
        Collider2D[] results = new Collider2D[10];
        int count = Physics2D.OverlapCollider(TailCollider, new ContactFilter2D().NoFilter(), results);

        for (int i = 0; i < count; i++)
        {
            if (results[i] != null && results[i].CompareTag("Player"))
            {
                _currentState = "fire";
                _animator.SetTrigger("fire");
                return;
            }
        }
    }

    public void StompTrigger()
    {
        Collider2D[] results = new Collider2D[10]; 
        int count = Physics2D.OverlapCollider(StompCollider, new ContactFilter2D().NoFilter(), results);

        for (int i = 0; i < count; i++)
        {
            if (results[i] != null && results[i].CompareTag("Player"))
            {
                _currentState = "stomp";
                _animator.SetTrigger("stomp");
                return;
            }
        }
    }

    public void ChargeTrigger()
    {
        Collider2D[] results = new Collider2D[10]; // container
        int count = Physics2D.OverlapCollider(ChargeCollider, new ContactFilter2D().NoFilter(), results);

        for (int i = 0; i < count; i++)
        {
            if (results[i] != null && results[i].CompareTag("Player"))
            {
                _currentState = "charging";
                _animator.SetTrigger("startCharge");
                _walkTarget = results[i].transform.position;
                return;
            }
        }   
    }



    // Called by animation event

    public void OnStompLanding()
    {
        StartCoroutine(StompGun.Fire());
    }

    public void FireTailGun()
    {
        StartCoroutine(TailGun.Fire());
    }

}
