using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Status : MonoBehaviour
{
    public float maxHp;
    public float hp;
    public float dmg;
    public float speed;
    public bool isDie = false;
    public float attackSpeed;

    private void Start()
    {
        hp = maxHp;
    }

    public void Damaged(float damage)
    {
        hp -= damage;

        if (hp <= 0)
        {
            isDie = true;
        }
    }

    public void Heal(int heal)
    {
        hp += heal;
        if (maxHp <= hp)
        {
            hp = maxHp;
        }
        UIManager.Instance.FindUIManager<GameUIManager>("GameUI").UpdateHpBar(maxHp, hp);
    }
}
