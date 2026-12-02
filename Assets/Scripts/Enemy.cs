using DG.Tweening;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float Health = 1;
    
    public Vector3 aa = new Vector3(-4, -1, 0);
    public Vector3 bb = new Vector3(-2, -3 , 0);
    public Vector3 cc = new Vector3(-5, 1 , 0);
    // private Vector3 cc  = new Vector3(10, -50, 0);

    private Vector3[] dih = new Vector3[3];
    
   

    private Sequence seq;
    
    private void Start()
    {
        //dih[0] = transform.position;
        dih[0] = aa;
        dih[1] = bb;
        dih[2] = cc;
        
        seq.Append(transform.DOPath(dih, 3, PathType.CatmullRom));
    }

    private void Update()
    {
        if (Health <= 0)
        {
            Destroy(gameObject);
        }
    }
}