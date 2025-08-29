using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ItemSlot : MonoBehaviour
{
    public int index;
    ItemData data;
    [SerializeField]
    private TextMeshProUGUI nameText;
    [SerializeField]
    private TextMeshProUGUI amountText;

    private InventoryUI inventoryUI;
    private void Awake()
    {
        inventoryUI = GetComponentInParent<InventoryUI>();
    }

    public void OnClickSelectItemSlot()
    {
        inventoryUI.nowSlot = this;
    }
    public void UpdateSlot()
    {
        if (PlayerManager.Instance.equipItems.Count > index)
        {
            nameText.gameObject.SetActive(true);
            amountText.gameObject.SetActive(true);

            data = PlayerManager.Instance.equipItems[index];
            nameText.text = data.name;
            amountText.text = data.stackCount.ToString();
        }
        else
        {
            nameText.gameObject.SetActive(false);
            amountText.gameObject.SetActive(false);
        }
    }
}
