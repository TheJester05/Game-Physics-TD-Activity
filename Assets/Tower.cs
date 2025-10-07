using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Tower : MonoBehaviour
{
    public float cInterval = 0.5f; // check every half second for enemies
    public float vRange = 15f; // detection range
    public LayerMask eLayer;
    public float attackRate = 2f; // attacks per second
    public float damage = 25f;

    private Transform cTarget;
    private float attackTimer;

    void Start()
    {
        StartCoroutine(CheckForEnemies());
    }

    IEnumerator CheckForEnemies()
    {
        while (true)
        {
            FindNearestEnemy();
            yield return new WaitForSeconds(cInterval);
        }
    }

    void FindNearestEnemy()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, vRange, eLayer);
        if (hits.Length == 0)
        {
            cTarget = null;
            return;
        }

        // Find the closest enemy
        Transform nearest = hits
            .Select(h => h.transform)
            .OrderBy(t => Vector3.Distance(transform.position, t.position))
            .First();

        cTarget = nearest;
    }

    void Update()
    {
        if (cTarget == null) return;

        // Drop target if out of range
        if (Vector3.Distance(transform.position, cTarget.position) > vRange)
        {
            cTarget = null;
            return;
        }

        // Attack logic
        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            Attack();
            attackTimer = 1f / attackRate;
        }
    }

    void Attack()
    {
        if (cTarget == null) return;

        Enemy enemy = cTarget.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDmg(damage);

            // If the enemy was destroyed, clear target
            if (enemy == null || enemy.Equals(null))
            {
                cTarget = null;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, vRange);
    }
}
