using System.Collections;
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
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        _animator.SetFloat("HorizontalSpeed", _rb.linearVelocityX);
    }


    private IEnumerator ShootTimer()
    {
        _isFiring = true;
        
        var BulletPos = transform.position.y + 0.75f;
        Instantiate(_bullet, new Vector2(transform.position.x, BulletPos), Quaternion.identity).GetComponent<Rigidbody2D>().linearVelocityY = _shootStrenght;;
        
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
          if (_isFiring == false) StartCoroutine(ShootTimer());
      }  

}
