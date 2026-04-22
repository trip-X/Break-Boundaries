using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EntityFX : MonoBehaviour
{
    protected Player player;    // 玩家实例
    protected SpriteRenderer sr;// 渲染器组件

    [Header("Pop Up Text")]
    [SerializeField] private GameObject popUpTextPrefab;    // 弹出文本预制体
    [Space]

    [Header("Flash FX")]
    [SerializeField] private float flashDuration; //被击中闪烁效果持续时间
    [SerializeField] private Material hitMat; //被击中所使用的材质
    private Material originalMat; //原本的材质

    // 异常状态的颜色配置
    [Header("Aliment colors")]
    [SerializeField] private Color[] chillColor;
    [SerializeField] private Color[] igniteColor;
    [SerializeField] private Color[] shockColor;

    // 异常状态的粒子特效
    [Header("Ailment particles")]
    [SerializeField] private ParticleSystem igniteFX;
    [SerializeField] private ParticleSystem chillFX;
    [SerializeField] private ParticleSystem shockFX;

    // 击中特效
    [Header("Hit FX")]
    [SerializeField] private GameObject hitFx;
    [SerializeField] private GameObject criticalHitFx;

    private GameObject myHealthBar;



    protected virtual void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        player = PlayerManager.instance.player;
        originalMat = sr.material;

        myHealthBar = GetComponentInChildren<UI_HealthBar>().gameObject;
    }

    // 创建弹出文本
    public void CreatePopUpText(string _text, Color _textColor)
    {
        float randomX = Random.Range(-1, 1);
        float randomY = Random.Range(3, 5);

        Vector3 positionOffset = new Vector3(randomX, randomY, 0);
        GameObject newText = Instantiate(popUpTextPrefab, transform.position + positionOffset, Quaternion.identity);

        newText.GetComponent<TextMeshPro>().text = _text;
        newText.GetComponent<TextMeshPro>().color = _textColor;
    }

    // 角色隐身
    public void MakeTransprent(bool _transprent)
    {
        if (_transprent)
        {
            myHealthBar.SetActive(false);
            sr.color = Color.clear;
        }
        else
        {
            myHealthBar.SetActive(true);
            sr.color = Color.white;
        }
    }

    private IEnumerator FlashFX()
    {
        sr.material = hitMat; // 切换为受击高亮材质
        Color currentColor = sr.color; // 保存当前颜色
        sr.color = Color.white; // 设置高亮颜色
        yield return new WaitForSeconds(flashDuration);  // 等待闪烁持续时间
        sr.color = currentColor; // 恢复原颜色
        sr.material = originalMat; // 恢复原材质
    }

    // 红色闪烁
    private void RedColorBlink()
    {
        if (sr.color != Color.white)
            sr.color = Color.white;
        else
            sr.color = Color.red;
    }

    // 取消所有颜色切换
    private void CancelolorChange()
    {
        CancelInvoke(); // 取消当前组件上所有尚未执行的Invoke调用，以及正在重复执行的InvokeRepeating调用。
        sr.color = Color.white;

        igniteFX.Stop();
        shockFX.Stop();
        chillFX.Stop();
    }

    // 冰冻特效
    public void ChillFxFor(float _second)
    {
        chillFX.Play();
        InvokeRepeating("ChillColorFx", 0, .3f);
        Invoke("CancelolorChange", _second);
    }

    // 灼烧特效
    public void IgniteFxFor(float _second)
    {
        igniteFX.Play();
        InvokeRepeating("IgniteColorFx", 0, .3f);
        Invoke("CancelolorChange", _second);
    }

    // 电击特效
    public void ShockFxFor(float _second)
    {
        shockFX.Play();
        InvokeRepeating("ShockColorFx", 0, .3f);
        Invoke("CancelolorChange", _second);
    }

    // 冰冻颜色切换
    private void ChillColorFx()
    {
        if (sr.color != chillColor[0])
            sr.color = chillColor[0];
        else
            sr.color = chillColor[1];
    }

    // 灼烧颜色切换
    private void IgniteColorFx()
    {
        if (sr.color != igniteColor[0])
            sr.color = igniteColor[0];
        else
            sr.color = igniteColor[1];
    }

    // 电击颜色切换
    private void ShockColorFx()
    {
        if (sr.color != shockColor[0])
            sr.color = shockColor[0];
        else
            sr.color = shockColor[1];
    }

    // 创建击中特效
    public void CreateHitFx(Transform _target, bool _critical)
    {
        // 随机位置以及旋转
        float zRotation = Random.Range(-90, 90);
        float xPosition = Random.Range(-.5f, .5f);
        float yPosition = Random.Range(-.5f, .5f);

        Vector3 hitFxRotation = new Vector3(0, 0, zRotation);

        GameObject hitPrefab = hitFx;

        if (_critical)
        {
            hitPrefab = criticalHitFx;

            float yRotation = 0;

            zRotation = Random.Range(-45, 45);

            // 根据角色方向调整特效
            if (GetComponent<Entity>().facingDir == -1)
                yRotation = 100;

            hitFxRotation = new Vector3(0, yRotation, zRotation);
        }
        
        GameObject newHitFx = Instantiate(hitPrefab, _target.position + new Vector3(xPosition, yPosition), Quaternion.identity); // 实例化击中特效预制体：位置为目标位置+随机偏移，默认旋转

        newHitFx.transform.Rotate(hitFxRotation); // 给特效设置旋转值

        Destroy(newHitFx, .5f);  // 销毁特效物体，释放资源
    }

    
}
