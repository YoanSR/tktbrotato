using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

public class EnemiesManager : MonoBehaviour
{
    [SerializeField] private GameObject _beePrefab;
    
    private Sequence _seq;
    
    void Start()
    {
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
                bee.GetComponent<Enemy>().cc = new Vector3(i * 0.5f + 0.5f, 2, 0);
            else
                bee.GetComponent<Enemy>().cc = new Vector3(i * 0.5f, 1, 0);
            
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
                bee.GetComponent<Enemy>().cc = new Vector3(i * 0.5f -0.5f, 2, 0);
            else
                bee.GetComponent<Enemy>().cc = new Vector3(i * 0.5f, 1, 0);
            
            yield return new WaitForSeconds(0.25f);
        }
    }

    private void Moving()
    {
        _seq = DOTween.Sequence();
        _seq.Append(transform.DOLocalMoveX(-2, 3f)).SetEase(Ease.Linear);
        _seq.Append(transform.DOLocalMoveX(2, 3f)).SetEase(Ease.Linear).OnComplete(Moving);
    }
}
