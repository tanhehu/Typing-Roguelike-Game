using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SpawnEnemy : MonoBehaviour
{
    private Vector3 playerPos => Player.Instance.transform.position;
    public List<EnemyBase> enemyPrefabs;
    public List<Transform> spawners;
    public int waveNum;
    private bool hasSpawn = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == (int)LayerMask.Player)
        {
            if (hasSpawn) return;

            Spawn(waveNum);
            hasSpawn = true;
        }
    }

    public void Spawn(int amount)
    {
        float timer = 0;
        for (int i = 0; i < amount; i++)
        {
            int random = UnityEngine.Random.Range(0, spawners.Capacity);
            StartCoroutine(SpawnEnemyCoroutine(spawners[random].transform.position, timer));
            timer++;
        }
    }

    protected virtual IEnumerator SpawnEnemyCoroutine(Vector3 pos, float timer)
    {
        yield return new WaitForSeconds(timer);
        int random = UnityEngine.Random.Range(0, enemyPrefabs.Capacity);
        EnemyBase enemy = CreateController.Instance.Create<EnemyBase>(enemyPrefabs[random]);
        var agent = enemy.GetComponent<NavMeshAgent>();
        if (agent != null)
            agent.Warp(pos);              // places the agent on the NavMesh at pos
        else
            enemy.transform.position = pos;
    }
}
