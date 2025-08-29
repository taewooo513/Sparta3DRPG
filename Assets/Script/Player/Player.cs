using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Status status;
    public float attackRange;
    public GameObject playerModel;

    private void Awake()
    {
        PlayerManager.Instance.player = this;
    }
    void Start()
    {
        status = gameObject.GetComponent<Status>();
    }
    public void Damaged(float dmg)
    {
        status.Damaged(dmg);
        UIManager.Instance.FindUIManager<GameUIManager>("GameUI").UpdateHpBar(status.maxHp, status.hp);
    }

    public void Heal(int val)
    {
        status.Heal(val);
        UIManager.Instance.FindUIManager<GameUIManager>("GameUI").UpdateHpBar(status.maxHp, status.hp);
    }

    public void Movement(Vector3 dir)
    {
        transform.position += dir * status.speed * Time.deltaTime;
        playerModel.transform.eulerAngles = new Vector3(0, -Mathf.Atan2(dir.z, dir.x) * 57.2958f - 90, 0);
    }
}
