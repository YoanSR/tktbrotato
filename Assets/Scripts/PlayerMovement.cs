using System;
using System.Collections;
using System.Timers;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    private Animator _animator;
    
    [SerializeField] private GameObject _bullet;
    
    [SerializeField] private float _speed;
    [SerializeField] private float _shootStrenght;
    [SerializeField] private float _shootRate;
    private bool _isFiring;
    [SerializeField] private int _bulletCount = 2;
    private float _reloadTimer;

    private Sequence _seq;

    private bool _damaged;

    [SerializeField] private GameObject _double;
    
    [SerializeField] private ParticleSystem _deathParticles;
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        //_animator.SetFloat("HorizontalSpeed", _rb.linearVelocityX);

        if (!_isFiring && _bulletCount < 2)
            _reloadTimer += Time.deltaTime;
        else _reloadTimer = 0;
        if (_reloadTimer > _shootRate)
        {
            _bulletCount = 2;
            _reloadTimer = 0;
        }
    }
    
    private IEnumerator ShootTimer()
    {
        _bulletCount--;
        _isFiring = true;
        
        var BulletPos = transform.position.y + 0.75f;
        Instantiate(_bullet, new Vector2(transform.position.x, BulletPos), Quaternion.identity).GetComponent<Rigidbody2D>().linearVelocityY = _shootStrenght;;
        
        if (_bulletCount <= 0)
            yield return new WaitForSeconds(_shootRate);
        
        _isFiring = false;
    }
    
    private void OnMove(InputValue value)
    {
        //Debug.Log(value.Get<Vector2>());
        _rb.linearVelocityX =  value.Get<Vector2>().x * _speed;
    }
        
    private void OnShoot(InputValue value)
    {
        if (_isFiring == false && _bulletCount > 0) StartCoroutine(ShootTimer());
    }

    private void OnDouble(InputValue value)
    {
        var more = Instantiate(_double, new Vector3(transform.position.x + 1, transform.position.y, transform.position.z), Quaternion.identity);
        more.transform.SetParent(transform);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.transform.tag == "Enemy" && _damaged == false)
            StartCoroutine(Death());
        /*
        _seq.Append(transform.DOMoveX(0, 3)).OnComplete(() =>
        {
            gameObject.GetComponent<PlayerInput>().enabled = true;
            _damaged = false;
        });*/
    }

    private IEnumerator Death()
    {
        _seq = DOTween.Sequence();
        gameObject.GetComponent<PlayerInput>().enabled = false;
        gameObject.GetComponent<SpriteRenderer>().enabled = false;
        
        _deathParticles.Play();
        yield return new WaitForSeconds(5);
        transform.position = new Vector3(0,-6.5f,0);
        gameObject.GetComponent<PlayerInput>().enabled = true;
        gameObject.GetComponent<SpriteRenderer>().enabled = true;

    }
}
