using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 敌人管理器
/// 管理所有存活敌人的注册和注销
/// </summary>
public class EnemyManager : Singleton<EnemyManager>
{
    private List<GameObject> aliveEnemies = new List<GameObject>();

    public List<GameObject> AliveEnemies => aliveEnemies;
    public int AliveCount => aliveEnemies.Count;

    /// <summary>注册敌人</summary>
    public void Register(GameObject enemy)
    {
        if (!aliveEnemies.Contains(enemy))
        {
            aliveEnemies.Add(enemy);
        }
    }

    /// <summary>注销敌人</summary>
    public void Unregister(GameObject enemy)
    {
        aliveEnemies.Remove(enemy);
    }

    /// <summary>清除所有敌人</summary>
    public void ClearAll()
    {
        for (int i = aliveEnemies.Count - 1; i >= 0; i--)
        {
            if (aliveEnemies[i] != null)
            {
                Destroy(aliveEnemies[i]);
            }
        }
        aliveEnemies.Clear();
    }

    /// <summary>获取指定范围内的敌人</summary>
    public List<GameObject> GetEnemiesInRange(Vector3 center, float range)
    {
        var result = new List<GameObject>();
        for (int i = 0; i < aliveEnemies.Count; i++)
        {
            if (aliveEnemies[i] == null) continue;
            if (Vector2.Distance(center, aliveEnemies[i].transform.position) <= range)
            {
                result.Add(aliveEnemies[i]);
            }
        }
        return result;
    }
}
