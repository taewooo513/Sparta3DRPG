using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLogic : MonoBehaviour
{
    public GameObject enemy;
    // Start is called before the first frame update
    void Start()
    {
        EnemyManager.Instance.AddEnemy(enemy, Vector3.zero);
        EnemyManager.Instance.AddEnemy(enemy, Vector3.left * 3);
        EnemyManager.Instance.AddEnemy(enemy, Vector3.right * 3);
    }


}
