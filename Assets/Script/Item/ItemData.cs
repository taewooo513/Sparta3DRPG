using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum ItemType
{
    Equipable,
    Consumable,
    Gold
}

[Serializable]
public class Stat
{
    public float dmg;
    public float hp;
    public float def;
    public float attackSpeed;
}

[CreateAssetMenu(fileName = "Item", menuName = "New Item")]
public class ItemData : ScriptableObject
{
    [Header("Info")]
    public string displayName;
    public string description;
    public ItemType type;
    public Sprite iCon;
    public GameObject dropPrefab;

    [Header("Stacking")] // 마나따윈 추가하지않는다 
    public bool isStack;
    public int maxStackAmount;
    public int stackCount;

    [Header("consumable")]
    public int value;

    [Header("Equip")]
    public Stat stat;
    public int level;
}
