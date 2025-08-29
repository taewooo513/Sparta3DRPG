using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public float delTime;
    float curTime;
    Status status;
    public bool isAttackEnd;
    PlayerController playerController;
    void Start()
    {
        playerController = GetComponentInParent<PlayerController>();
        status = GetComponentInParent<Status>();
    }

    private void OnEnable()
    {
        curTime = 0;
        isAttackEnd = true;
    }

    // Update is called once per frame
    void Update()
    {
        curTime += Time.deltaTime;
        if (curTime > delTime)
        {
            gameObject.SetActive(false);
            playerController.playerState = PlayerState.move;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.TryGetComponent(out Enemy enemy))
        {
            enemy.Damaged(status.dmg);
        }
    }
}
