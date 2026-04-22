using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class UI_VolumeSilder : MonoBehaviour
{
    public Slider slider;       // 音量条
    public string parameter;    // audioMixer参数

    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private float multiplier;  // 放大器

    // 依据音量条调整音量
    public void SliderValue(float _value)
    {
        audioMixer.SetFloat(parameter, Mathf.Log10(_value) * multiplier);
    }

    // 加载音量条
    public void LoadSlider(float _value)
    {
        if (_value >= 0.001f)
        {
            slider.value = _value;
        }
    }
}
