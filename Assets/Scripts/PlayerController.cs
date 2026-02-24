using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private SpriteRenderer _gun;
    [SerializeField] private float _health;
    [SerializeField] private AudioClip[] _audios;
    [SerializeField] private Slider _HPSlider;

    private Rigidbody2D _rb;
    private Vector2 _move;
    private Camera _camera;
    private Animator _animator;
    private AudioSource _source;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _camera = Camera.main;
        _animator = GetComponent<Animator>();
        _source = GetComponent<AudioSource>();
        _HPSlider.maxValue = _health;
        _HPSlider.value = _health;
    }

    void FixedUpdate()
    {
        _move.x = Input.GetAxis("Horizontal");
        _move.y = Input.GetAxis("Vertical");
        _rb.velocity = Vector2.ClampMagnitude(_move, 1) * _speed;

        if (Time.timeScale == 1)
        {
            if (Input.mousePosition.x < _camera.pixelWidth / 2)
            {
                transform.rotation = Quaternion.Euler(Vector2.up * 180);
                _gun.flipY = true;
            }
            if (Input.mousePosition.x > _camera.pixelWidth / 2)
            {
                transform.rotation = Quaternion.identity;
                _gun.flipY = false;
            }
        }

        //if (_move.x != 0 || _move.y != 0)
        //    _animator.SetBool("Run", true);
        //else
        //    _animator.SetBool("Run", false);

        _animator.SetBool("Run", _move.x != 0 || _move.y != 0);
    }

    public void TakeDamage(float damage)
    {
        _health -= damage;
        _HPSlider.value = _health;

        if (_health <= 0 && enabled)
        {
            _animator.SetTrigger("Dead");
            enabled = false;
            _gun.gameObject.SetActive(false);
            _source.PlayOneShot(_audios[0]);
            Menu.action.Invoke();
        }
        else if (enabled)
        {
            _source.PlayOneShot(_audios[1]);
        }
    }
}
