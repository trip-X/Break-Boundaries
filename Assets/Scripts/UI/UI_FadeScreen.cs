using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_FadeScreen : MonoBehaviour
{
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void FadeIn() => anim.SetTrigger("fadeIn");  // 触发渐入动画
    public void FadeOut() => anim.SetTrigger("fadeOut"); // 触发渐出动画

}
