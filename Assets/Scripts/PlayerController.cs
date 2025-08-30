using System;
using UnityEditor;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Vector2 _MovementInput = new();
    private Rigidbody2D _rb;
    private Animator _animator;
    private Player _player;

    void Start()
    {
        _MovementInput = new Vector2(transform.position.x, transform.position.y);
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _player = GetComponent<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        //pause
        if (Input.GetButtonDown("Pause"))
        {
            Time.timeScale = Time.timeScale == 0 ? 1 : 0;
        }


        //movement
        _MovementInput = new Vector2(Input.GetAxis("Horizontal") , Input.GetAxis("Vertical"));
        _MovementInput.Normalize();
        if (_MovementInput.x > .1f) transform.localScale = new Vector2(-1, 1);
        else if (_MovementInput.x < - .1f) transform.localScale = new Vector2(1, 1);

        if(Math.Abs(_MovementInput.magnitude) > .1f)
        {
            _animator.SetBool("isWalking", true);
        }
        else
        {
            _animator.SetBool("isWalking", false);
        }
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _MovementInput * (_player?.CharacterStats?.MovementSpeed ?? 1);
    }
}
