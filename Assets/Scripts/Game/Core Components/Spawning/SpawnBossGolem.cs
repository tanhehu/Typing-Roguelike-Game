using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SpawnBossGolem : SpawnEnemy
{
    public List<Transform> enemySpawners;

    protected override IEnumerator SpawnEnemyCoroutine(Vector3 pos, float timer)
    {
        yield return new WaitForSeconds(timer);
        int random = UnityEngine.Random.Range(0, enemyPrefabs.Capacity);
        EnemyBase enemy = CreateController.Instance.Create<EnemyBase>(enemyPrefabs[random]);
        GolemBoss.Instance.spawnEnemy.spawners = enemySpawners;
        var agent = enemy.GetComponent<NavMeshAgent>();
        if (agent != null)
            agent.Warp(pos);              // places the agent on the NavMesh at pos
        else
            enemy.transform.position = pos;
    }
}
