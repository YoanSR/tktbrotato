using DG.Tweening;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float Health = 1;
    
    public Vector3 aa = new Vector3(-4, -1, 0);
    public Vector3 bb = new Vector3(-2, -2 , 0);
    public Vector3 cc = new Vector3(-5, 3 , 0);
    // private Vector3 cc  = new Vector3(10, -50, 0);

    private Vector3[] dih = new Vector3[3];

    [SerializeField] private GameObject _firstWaypointAttack;
    private GameObject _secondWaypointAttack;
    private GameObject _thirdWaypointAttack;
    
    private Vector3[] _attack = new Vector3[3];

    private Tween _attackTween;

    private GameObject _bullet;

    private Sequence seq;
    
    private void Start()
    {
        //dih[0] = transform.position;
        dih[0] = aa;
        dih[1] = bb;
        dih[2] = cc;
        
        seq.Append(transform.DOPath(dih, 3, PathType.CatmullRom));

        _firstWaypointAttack = GameObject.Find("FirstWaypoint"); 
        _secondWaypointAttack = GameObject.Find("SecondWaypoint");
        _thirdWaypointAttack = GameObject.Find("ThirdWaypoint");
        
        _attack[0] = _firstWaypointAttack.transform.position;
        _attack[1] = _secondWaypointAttack.transform.position;
        _attack[2] = _thirdWaypointAttack.transform.position;
    }

    private void Update()
    {
        if (Health <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void Attack()
    {
        seq = DOTween.Sequence();
        for (int i = 0; i < _attack.Length; i++)
        {
            _attack[i].x = Random.Range(-6, 6);
        } 
        seq.Append(transform.DOPath(_attack, 4, PathType.CatmullRom).SetLoops(2, LoopType.Yoyo).SetEase(Ease.InSine));

        // for (int i = 0; i < 10; i++)
        // {
        //     
        //     var pull = Random.Range(0,5);
        //     Debug.Log(pull);
        //     if (pull >= 0)
        //     {
        //         Debug.Log("qszdfghfgkj");
        //         var instantiatedBullet = Instantiate(_bullet, transform.position, transform.rotation);
        //         instantiatedBullet.GetComponent<Rigidbody2D>().linearVelocityY = -20;
        //     }
        // }

    }
}