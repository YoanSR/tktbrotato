using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemiesManager : MonoBehaviour
{
    [SerializeField] private GameObject _beePrefab;
    
    private Sequence _seq;

    private int _attackingEnemies; 
    
    void Start()
    {
        Screen.SetResolution(600, 800, false);
        StartCoroutine(SpawnLeft());
        StartCoroutine(SpawnRight());
    }

    private IEnumerator SpawnLeft()
    {
        for (int i = -10; i < 0; i++)
        {
            
            var bee = Instantiate(_beePrefab, new Vector3(transform.position.x, transform.position.y + 6), this.transform.rotation);
            bee.transform.parent = transform;
            
            if (i % 2 == 0)
                bee.GetComponent<Enemy>().cc = new Vector3(i * 0.5f + 0.5f, 4, 0);
            else
                bee.GetComponent<Enemy>().cc = new Vector3(i * 0.5f, 3, 0);
            
            yield return new WaitForSeconds(0.25f);
        }


        yield return new WaitForSeconds(3);
        Moving();
    }

    private IEnumerator SpawnRight()
    {
        for (int i = 10; i > 0; i--)
        {
                        
            var bee = Instantiate(_beePrefab, new Vector3(transform.position.x, transform.position.y + 6), this.transform.rotation);
            bee.transform.parent = transform;

            bee.GetComponent<Enemy>().aa.x = bee.GetComponent<Enemy>().aa.x * -1;
            bee.GetComponent<Enemy>().bb.x = bee.GetComponent<Enemy>().bb.x * -1;
            
            if (i % 2 == 0)
                bee.GetComponent<Enemy>().cc = new Vector3(i * 0.5f -0.5f, 4, 0);
            else
                bee.GetComponent<Enemy>().cc = new Vector3(i * 0.5f, 3, 0);
            
            yield return new WaitForSeconds(0.25f);
        }
    }

    private void Moving()
    {
        _seq = DOTween.Sequence();
        _seq.Append(transform.DOLocalMoveX(-1, 5f)).SetEase(Ease.Linear);
        _seq.Append(transform.DOLocalMoveX(1, 5f)).SetEase(Ease.Linear).OnComplete(() =>
        {
            RandomRoll();
            Moving();
        }) ;
    }

    private void RandomRoll()
    {
        _attackingEnemies = 0;
        
        for (int i = 0; i < transform.childCount; i++)
        {
            if (_attackingEnemies >= 2)
                break;
            var pull = Random.Range(0, 5);
            Debug.Log(pull);
            if (pull == 1)
            {
                _attackingEnemies++;
                Transform enemy;
                enemy = transform.GetChild(i);
                enemy.GetComponent<Enemy>().Attack();
            }
        }
        
        // foreach (GameObject enemy in transform.GetChild(transform.childCount))
        // {
        //     var pull = Random.Range(0, 1);
        //     if(pull == 1)
        //         enemy.GetComponent<Enemy>().Attack();
        // }
    }
}
