using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    Status status;
    public float attackRange;
    public float moveRange;
    public int dropCount;
    public GameObject[] dropItem;
    private void Start()
    {
        status = GetComponent<Status>();
    }

    private void Update()
    {
        Movement();
    }

    protected virtual void Movement()
    {

    }

    public void Damaged(float dmg)
    {
        status.Damaged(dmg);
        if (status.isDie == true)
        {
            EnemyManager.Instance.DeleteEnemy(this);
            for (int i = 0; i < dropCount; i++)
            {
                DropItem();
            }
            Destroy(gameObject);
        }
    }

    public void DropItem() // 시간관계상
    {
        int val = Random.Range(0, 10);
        if (val == 0 || val == 1)
        {
            Instantiate(dropItem[0], transform.position, Quaternion.identity);
        }
        else if (val == 2)
        {
            if (Random.Range(0, 2) == 1)
            {
                Instantiate(dropItem[1], transform.position, Quaternion.identity);
            }
            else
            {
                Instantiate(dropItem[2], transform.position, Quaternion.identity);
            }
        }
        else
        {
            Instantiate(dropItem[3], transform.position, Quaternion.identity);
        }
    }
}
