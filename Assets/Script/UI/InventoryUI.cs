using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoUIManager
{
    private ItemSlot[] itemSlots;
    public ItemSlot nowSlot;
    public ItemData[] datas;

    private void Start()
    {
        itemSlots = new ItemSlot[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            Debug.Log(transform.GetChild(i).name);
            itemSlots[i] = transform.GetChild(i).GetComponent<ItemSlot>();
            itemSlots[i].index = i;
            itemSlots[i].UpdateSlot();
        }
    }
    public void OnClickEquipButton()
    {
        PlayerManager.Instance.EquipItem(nowSlot.index);
        UpdateUI();
    }

    public void OnClickUpgradButton()
    {
        PlayerManager.Instance.UpgradeItem(nowSlot.index, datas);
        UpdateUI();
    }

    public void UpdateUI()
    {
        for (int i = 0; i < itemSlots.Length; i++)
        {
            itemSlots[i].UpdateSlot();
        }
    }
}
