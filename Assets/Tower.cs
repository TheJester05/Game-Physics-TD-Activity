using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Tower : MonoBehaviour
{
    public float cInterval = 2.5f;
    public float vRange = 10f;
    public Transform head;
    public LayerMask eLayer;
    private Transform cTarget;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(CheckForEnemies());

    }
    IEnumerator CheckForEnemies()
    {
        while (true)
        {
            yield return new WaitForSeconds(cInterval);
            FindNearestEnemy();
        }
    }
    
    void FindNearestEnemy()
    {
        Collider[]hits = Physics.OverlapSphere(transform.position, vRange, eLayer);
        if (hits.Length == 0 )
        {
            cTarget = null;
            return;
        }
        Transform nearest = hits
            .Select(h => h.transform)
            .OrderBy(t => Vector3.Distance(transform.position, t.position))
            .First();
        cTarget = nearest;

    }
    // Update is called once per frame
    void Update()
    {
        if (cTarget != null)
        {
            if(Vector3.Distance(transform.position, cTarget.position) > vRange)
            {
                cTarget = null;
                FindNearestEnemy() ;
                return;
            }
            Vector3 direction = cTarget.position - transform.position;
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            if (head != null)
                head.rotation = Quaternion.Lerp(head.rotation, lookRotation, Time.deltaTime * 5f);
        }
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, vRange);
    }
}
