using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawn_Controller : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player")) // 判断碰撞目标的层是否为设定的目标层
        {
            int enemyLevel = GameManager.instance.GetEnemyLevel();
            GameManager.instance.EnemyAdd();

            GameObject newEnemy = Instantiate(enemy, transform.position + new Vector3(Random.Range(3, 6), 5, 0), Quaternion.identity);
            newEnemy.GetComponent<EnemyStats>().SetLevel(enemyLevel);
            newEnemy.GetComponentInChildren<UI_HealthBar>().LevelUpdate(enemyLevel);
        }
       
    }
}
