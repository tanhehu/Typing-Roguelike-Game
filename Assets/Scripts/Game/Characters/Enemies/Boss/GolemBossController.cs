using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolemBoss : SingletonMonobehaviour<GolemBossController> { }

public class GolemBossController : EnemyBase
{
    public GolemBossState currentState;
    public SpawnEnemy spawnEnemy;

    [SerializeField] private BulletController bulletPrb;
    public bool hasSpawn = false;
    public HealthController health;

    public override void Awake() { }
    public override void Start()
    {
        base.Start();
        word.DisableWord();
        ChangeState(new GolemBossSpawnState(this));
        wordOffset = new Vector3(0, 2, 0);
        spawnEnemy.waveNum = 100;
    }

    public override void Update()
    {
        Move();
        Flip();

        currentState?.Update();
    }


    public void ChangeState(GolemBossState next)
    {
        currentState?.Exit();
        currentState = next;
        currentState?.Enter();
    }

    public void CheckAnimEnd()
    {
        ChangeState(new GolemBossIdleWalkState(this));
    }

    #region Interfaces
    public override void OnHit(float damage = 0) 
    {
        health.ChangeHealth(-1);
        if (health.currentHealth > 0) ChangeState(new GolemBossIdleWalkState(this));
        else { ChangeState(new GolemBossDeathState(this)); }
    }

    public override void OnDeath()
    {
        StartCoroutine(OnWinCoroutine());
    }
    #endregion

    private IEnumerator OnWinCoroutine()
    {
        yield return new WaitForSeconds(3);
        gameObject.SetActive(false);
        MenuController.Instance.OnWin();
    }

    public void Recover()
    {
        SpawnWord();
        word.DisableWord();
    }

    public void Shoot()
    {
        float shootTimeDelay = 0;
        for(int i = 0; i < 4; i++)
        {
            StartCoroutine(BulletDelay(Player.Instance.transform.position, shootTimeDelay));
            shootTimeDelay += UnityEngine.Random.Range(0.5f, 1);
        }
        ChangeState(new GolemBossIdleWalkState(this));
    }

    private IEnumerator BulletDelay(Vector3 pos, float time)
    {
        yield return new WaitForSeconds(time);
        MoveController bullet = CreateController.Instance.Create<BulletController>(bulletPrb);
        bullet.transform.position = pos + new Vector3(-10, UnityEngine.Random.Range(-8, 8), 0);
        bullet.Direction = Vector3.right;
    }
}
