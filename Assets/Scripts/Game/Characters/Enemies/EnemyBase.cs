using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyBase : AllCharacterBase, IDropPowerup
{
    [SerializeField] private DropPowerup dropPowerup;
    [SerializeField] Transform target;

    [Header("Combat")]
    public float range;
    public float damage;

    private Vector3 playerPos => Player.Instance.transform.position;
    private Vector3 distance => playerPos - transform.position;

    public Action<DropChance> dropTrigger { get; set; }

    NavMeshAgent agent;

    protected override void OnEnable()
    {
        base.OnEnable();
        dropPowerup.holder = this;
    }

    public virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    public override void Start()
    {
        base.Start();
        if(agent != null)
        {
            agent.speed = UnityEngine.Random.Range(1, 2);                          // Vary enemies speed
        }
        target = Player.Instance.transform;
    }

    public override void Update()
    {
        base.Update();
    }

    private void FixedUpdate()
    {
        if (agent == null) return;

        if (agent.enabled)
        {
            agent.SetDestination(target.position);
        }
    }

    #region Base

    public override void Attack()
    {
        isAttacking = distance.magnitude <= range ? true : false;
    }

    public override void Flip()
    {
        if((distance.x > 0 && !isFacingRight) || (distance.x <= 0 && isFacingRight))            // Direction changes
        {
            base.Flip();
        }
    }

    public override void Animation()
    {
        isWalking = distance.magnitude > range && !isAttacking && move.Speed != 0;
        base.Animation();
    }

    #endregion

    #region Interfaces

    public override void OnDeath()
    {
        TutorialController tutorial = TutorialController.Instance;
        if (tutorial != null) tutorial.killCount++;

        GolemBossController golem = GolemBoss.Instance;
        if (golem != null) golem.spawnEnemy.waveNum--;

        StartCoroutine(OnDeathCoroutine());
    }

    #endregion

    protected virtual IEnumerator OnDeathCoroutine()
    {
        yield return new WaitForSeconds(1);
        this.gameObject.SetActive(false);
    }

    public override void SpawnWord()
    {
        base.SpawnWord();                                      
        word.text.text = WordList.Instance.RandomizeWord(this);                                 // Choose a word from the word pool using its index                  
    }

    #region Gizmo
    public void DrawRange()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);                                       // Draw enemy range on Scene tab
    }

    public void OnDrawGizmos()
    {
        DrawRange();
    }
    #endregion

    public void SetSpeed(EnemyBase enemy, float speed)
    {
        enemy.move.Speed = speed;
    }

    public void SetPowerupChance(EnemyBase enemy, bool drop)
    {
        enemy.dropPowerup.drop = drop;
    }
}
