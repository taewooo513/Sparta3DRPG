using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public enum PlayerState
{
    move,
    attack,
    die,
    idle
}
public class PlayerController : MonoBehaviour
{
    public PlayerState playerState;
    public GameObject attackObj;

    private Player player;
    private Enemy nearEnemy;
    private Vector3 directionPlayerToEnemy;
    bool isAttack = false;
    private float curAttackTime;
    private void Start()
    {
        player = transform.GetComponent<Player>();
        playerState = PlayerState.move;
    }

    private void Update()
    {
        FindNearEnemy();
        switch (playerState)
        {
            case PlayerState.attack:
                break;
            case PlayerState.move:
                curAttackTime += Time.deltaTime;
                Movement();
                AttackEnemyDistance();
                break;
            case PlayerState.idle:
                float dist = Vector3.Distance(nearEnemy.transform.position, transform.position);
                curAttackTime += Time.deltaTime;
                if (dist > player.attackRange)
                {
                    playerState = PlayerState.move;
                }
                if (curAttackTime >= player.status.attackSpeed)
                {
                    playerState = PlayerState.attack;
                    Attack();
                    curAttackTime = 0;
                }
                break;
            case PlayerState.die:
                break;
        }
    }

    public void Damaged(float dmg)
    {
        player.Damaged(dmg);
    }

    private void Movement()
    {
        if (directionPlayerToEnemy != Vector3.zero)
            player.Movement(directionPlayerToEnemy);
    }

    private void FindNearEnemy()
    {
        nearEnemy = EnemyManager.Instance.FindNearenemy(transform.position);
        if (nearEnemy != null)
        {
            directionPlayerToEnemy = nearEnemy.transform.position - transform.position;
            directionPlayerToEnemy = directionPlayerToEnemy.normalized;
        }
    }

    private void AttackEnemyDistance()
    {
        if (nearEnemy == null)
        {
            return;
        }

        float dist = Vector3.Distance(nearEnemy.transform.position, transform.position);
        if (dist <= player.attackRange)
        {
            playerState = PlayerState.idle;
        }
    }

    private void Attack()
    {
        attackObj.SetActive(true);
    }
}
