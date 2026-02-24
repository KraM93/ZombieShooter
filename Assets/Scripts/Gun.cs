using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private GameObject _bullet;
    [SerializeField] private Transform _muzzle;

    private Camera _camera;
    private AudioSource _source;

    void Start()
    {
        _camera = Camera.main;
        _source = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Time.timeScale == 1)
        {
            Vector3 mouse = _camera.ScreenToWorldPoint(Input.mousePosition) - transform.position;
            float rotate = Mathf.Atan2(mouse.y, mouse.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, rotate);

            if (Input.GetMouseButtonDown(0))
            {
                _source.Play();
                GameObject bullet = Instantiate(_bullet, _muzzle.position, _muzzle.rotation);
            }
        }
    }
}

