using System;
using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private ParticleSystem _breakParticles;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _breakParticles = GameObject.Find("BreakParticles").GetComponent<ParticleSystem>();
        StartCoroutine(DespawnBullet());
    }

    private IEnumerator DespawnBullet()
    {
        yield return new WaitForSeconds(1f);
        
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Enemy")
        {
            other.GetComponent<Enemy>().Health--;
            _breakParticles.transform.position = transform.position;
            _breakParticles.Play();
        }
        

        
        Destroy(gameObject);
    }
}
