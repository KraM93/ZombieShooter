using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private PlayerController _player;
    [SerializeField] private float _speed;
    [SerializeField] private float _health;
    [SerializeField] private float _damage;

    private Rigidbody2D _rb;
    private Animator _animator;
    private SpriteRenderer _sr;
    
    public void SetPlayer(PlayerController player)
    {
        _player = player;
    }

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _sr = GetComponent<SpriteRenderer>();

        InvokeRepeating(nameof(Attack), 0, 1);
    }

    void Update()
    {
        _rb.velocity = (_player.transform.position - transform.position).normalized * _speed;
        
        if (transform.position.x < _player.transform.position.x)
            _sr.flipX = false;
        if (transform.position.x > _player.transform.position.x)
            _sr.flipX = true;

        
    }

    public void TakeDamage(float damage)
    {
        _health -= damage;

        if (_health <= 0)
        {
            _animator.SetBool("Dead", true);
            GetComponent<Collider2D>().enabled = false;
            CancelInvoke();
            Spawner.action.Invoke();
            enabled = false;
            Destroy(gameObject, 2);
            _rb.bodyType = RigidbodyType2D.Static;
        }
        else
            _animator.SetTrigger("Hit");
    }

    private void Attack()
    {
        if (Vector2.Distance(transform.position, _player.transform.position) < 1.5f)
        {
            _player.TakeDamage(_damage);
        }
    }
}
