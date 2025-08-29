using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerManager : Singleton<PlayerManager>
{
    public Player player;
    public List<ItemData> consumableItems;
    public List<ItemData> equipItems;
    public ItemData nowEquipItems;


    public int gold = 0;
    public int stage = 0;
    public void Start()
    {
        consumableItems = new List<ItemData>();
        equipItems = new List<ItemData>();
    }

    public void GetGold(int val)
    {
        gold += val;
        UIManager.Instance.FindUIManager<GameUIManager>("GameUI").UpdateGoldText(gold);
    }

    public void GetConsumableItem(ItemData itemData)
    {
        for (int i = 0; i < consumableItems.Count; i++)
        {
            if (consumableItems[i].name == itemData.name)
            {
                consumableItems[i].stackCount++;
                return;
            }
        }
        consumableItems.Add(itemData);
    }
    public void GetEquipItem(ItemData itemData)
    {
        for (int i = 0; i < equipItems.Count; i++)
        {
            if (equipItems[i].name == itemData.name)
            {
                equipItems[i].stackCount++;
                // 이코드를 짜두고 알아본건데 
                return;
            }
        }
        equipItems.Add(itemData);
    }
    public void RemoveConsumableItem(ItemData itemData)
    {
        consumableItems.Remove(itemData);
    }

    public void EquipItem(int index)
    {
        if (equipItems.Count > index)
        {
            if (equipItems[index] == nowEquipItems)
            {
                nowEquipItems = null;
            }
            else
            {
                nowEquipItems = equipItems[index];
            }
        }
    }
    public void UpgradeItem(int index, ItemData[] itemData)
    {
        if (equipItems.Count > index)
        {
            if (equipItems[index].stackCount >= 3)
            {
                equipItems[index].stackCount -= 3;
                bool noFind = false;
                for (int i = 0; i < equipItems.Count; i++)
                {
                    if (equipItems[index].level + 1 == equipItems[i].level)
                    {
                        equipItems[i].stackCount++;
                        noFind = true;
                        break;
                    }
                }
                if (noFind == false)
                {
                    if(equipItems!= null)
                    equipItems.Add(Instantiate(itemData[equipItems[index].level]));
                }
                if (equipItems[index].stackCount <= 0)
                {
                    equipItems.Remove(equipItems[index]);
                }
            }
        }
    }

    public void UseConsumableItem(int index)
    {
        if (consumableItems.Count <= index)
        {
            if (consumableItems[index].stackCount > 0)
            {
                consumableItems[index].stackCount--;
                player.Heal(consumableItems[index].value);
                if (consumableItems[index].stackCount <= 0)
                {
                    RemoveConsumableItem(consumableItems[index]);
                }
            }
            else
            {
                RemoveConsumableItem(consumableItems[index]);
            }
        }
    }
}
