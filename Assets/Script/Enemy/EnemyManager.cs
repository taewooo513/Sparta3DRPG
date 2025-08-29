using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : Singleton<EnemyManager>
{
    List<Enemy> enemies = new List<Enemy>();

    public void AddEnemy(GameObject gameObject, Vector3 pos)
    {
        Enemy enemy = Instantiate(gameObject, pos, Quaternion.identity).GetComponent<Enemy>();
        Debug.Log(enemy);
        if (enemies == null)
        {
            enemies = new List<Enemy>();
        }
        enemies.Add(enemy);
    }

    public Enemy FindNearenemy(Vector3 playerPos)
    {
        if (enemies == null)
        {
            return null;
        }
        if (enemies.Count == 0)
        {
            return null;
        }
        enemies.Sort((Enemy a, Enemy b) =>
        {
            float aDist = Vector3.Distance(playerPos, a.transform.position);
            float bDist = Vector3.Distance(playerPos, b.transform.position);
            return aDist < bDist ? -1 : 1;
        });

        return enemies[0];
    }

    public void DeleteEnemy(Enemy enemy)
    {
        if (enemies.Count != 0)
        {
            enemies.Remove(enemy);
        }
        IsClear();
    }

    public bool IsClear()
    {
        if (enemies.Count == 0)
        {
            GameManager.Instance.GameClear();
            return true;
        }
        return false;
    }

    public void ClearEnemy()
    {
        enemies.Clear();
    }
}
