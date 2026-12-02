using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Galaga : Enemy
{
    private SpriteRenderer _spriteRenderer;
    
    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (Health < 2 && _spriteRenderer.color != Color.blue)
            _spriteRenderer.color = Color.blue;
        
        if (Health <= 0)
        {
            Destroy(gameObject);
        }
        
        //transform.GetComponent<Rigidbody2D>().MovePosition(Vector3.Lerp(transform.position, aa + bb + cc, 1000));
        //seq.Append(transform.DOMove(DOCurve(transform, aa + bb, 1), 3));
 

    }
}