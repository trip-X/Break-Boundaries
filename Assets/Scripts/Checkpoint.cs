using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private Animator anim;
    public string id;               // 检查点id
    public bool activationStatus;   // 检查点激活状态
    private bool isPlayerInRange;
    private float inputCooldown = 0.2f; // 冷却时间0.2秒
    private float lastInputTime;

    [SerializeField] private TextMeshProUGUI Level;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Time.time - lastInputTime < inputCooldown) return;

        if (isPlayerInRange)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                GameManager.instance.EnemyLevelUp();
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                GameManager.instance.EnemyLevelDown();
            }
        }

        Level.text = "敌人等级：LV." + GameManager.instance.GetEnemyLevel().ToString();
    }

    [ContextMenu("Generate checkpoint id")]
    // 生成检查点id
    private void GenerateId()
    {
        id = System.Guid.NewGuid().ToString();
    }

    // 有玩家经过就点亮
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>() != null)
        {
            ActivateCheckpoint();
            isPlayerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>() != null)
        {
            isPlayerInRange = false;
        }
    }

    // 点亮检查点
    public void ActivateCheckpoint()
    {
        if(!activationStatus)
            AudioManager.instance.PlaySFX(5, transform);
        activationStatus = true;
        anim.SetBool("active", true);
    }
}
