using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFX : EntityFX
{
    [Header("After image FX")]
    [SerializeField] private GameObject afterImagePrefab;   // 残影预制体
    [SerializeField] private float afterImageCooldown;      // 残影生成冷却时间
    [SerializeField] private float colorLooseRate;          // 残影消失速率
    private float afterImageCooldownTimer;                  // 残影冷却计时器(多久产生一个残影)

    [Header("Screen shake FX")]
    [SerializeField] private float shakeMultiplier; // 屏幕震动倍率
    public Vector3 shakeSwordImpact;                // 剑击命中时的震动参数
    public Vector3 shakeHighDamage;                 // 暴击命中时的震动参数
    private CinemachineImpulseSource screenShake;   // 触发屏幕震动

    [Space]
    [SerializeField] private ParticleSystem dustFx; // 灰尘粒子特效组

    protected override void Start()
    {
        base.Start();
        screenShake = GetComponent<CinemachineImpulseSource>();
    }

    private void Update()
    {
        afterImageCooldownTimer -= Time.deltaTime;
    }

    // 生成玩家残影
    public void CreateAfterImage()
    {
        if (afterImageCooldownTimer < 0)
        {
            afterImageCooldownTimer = afterImageCooldown;
            GameObject newAfterImage = Instantiate(afterImagePrefab, transform.position, transform.rotation);
            newAfterImage.GetComponent<AfterImageFX>().SetupAfterImage(colorLooseRate, sr.sprite);
        }
    }

    // 屏幕震动
    public void ScreenShake(Vector3 _shakePower)
    {
        screenShake.m_DefaultVelocity = new Vector3(_shakePower.x * player.facingDir, _shakePower.y) * shakeMultiplier; // 设置震动源的默认速度
        screenShake.GenerateImpulse();  // 生成震动脉冲，触发屏幕震动
    }

    // 播放灰尘粒子特效
    public void PlayDustFX()
    {
        if (dustFx != null)
            dustFx.Play();
    }
}
