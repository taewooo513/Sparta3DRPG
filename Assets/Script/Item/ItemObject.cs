using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface Item
{
    public void GetItem();
}

public class ItemObject : MonoBehaviour, Item
{
    public ItemData data;
    public float getTime;
    public float maxPower;
    public float minPower;
    public float getSpeed;
    bool isGetStart = false;
    private float getLerpTime;
    Vector3 startPos;
    private void Start()
    {
        GetComponent<Rigidbody>().AddForce(
            new Vector3(Random.Range(-maxPower, maxPower),
            Random.Range(minPower, maxPower),
            Random.Range(-maxPower, maxPower)), ForceMode.Impulse);
        Invoke("StartGetItem", getTime);
    }

    public void Update()
    {
        if (isGetStart)
        {
            GettingItem();
        }
    }

    public void GetItem() // 획득시 실행될 함수
    {
        switch (data.type)
        {
            case ItemType.Gold:
                PlayerManager.Instance.GetGold(data.value);
                break;
            case ItemType.Consumable:
                PlayerManager.Instance.GetConsumableItem(data);
                break;
            case ItemType.Equipable:
                PlayerManager.Instance.GetEquipItem(data);
                break;
        }
        Destroy(gameObject);
    }

    void StartGetItem()
    {
        isGetStart = true;
        startPos = transform.position;
    }

    // 드랍시 플레이어 추적하여 획득
    void GettingItem()
    {
        getLerpTime += Time.deltaTime * getSpeed;
        // 러프로 구현할까 방향으로 구현할까 하다 많은 아이템이 한번에 먹어지는걸 구현하고싶어 람다로 함
        transform.position = Vector3.Lerp(startPos, PlayerManager.Instance.player.transform.position, getLerpTime);
        if (getLerpTime > 1)
        {
            GetItem();
        }
    }
}
