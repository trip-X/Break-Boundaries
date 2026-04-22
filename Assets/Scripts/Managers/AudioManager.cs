using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [SerializeField] private float sfxMinimumDistance; // 音效最小生效距离
    [SerializeField] private AudioSource[] sfx; // 音效音频源数组，存储所有可播放的音效
    [SerializeField] private AudioSource[] bgm; // 背景音乐音频源数组，存储所有可播放的BGM

    public bool playBgm;    // 是否播放背景音乐的标记
    private int bgmIndex;   // 当前正在播放的BGM索引

    private bool canPlaySFX;// 是否播放SFX标记

    private void Awake()
    {
        if (instance != null)
            Destroy(instance.gameObject);
        else
            instance = this;

        Invoke("AllowSFX", 1f);
    }

    private void Update()
    {
        if (!playBgm)       // 如果关闭了BGM播放开关
            StopAllBGM();   // 停止所有正在播放的BGM
        else
        {
            if (!bgm[bgmIndex].isPlaying)   // 如果当前索引对应的BGM没有在播放
                PlayBGM(bgmIndex);          // 重新播放当前索引的BGM
        }
    }

    // 播放指定索引的音效
    public void PlaySFX(int _sfxIndex, Transform _source)
    {
        //if (sfx[_sfxIndex].isPlaying)
        //    return;

        if (_source != null && Vector2.Distance(PlayerManager.instance.player.transform.position, _source.position) > sfxMinimumDistance)
            return;

        if (!canPlaySFX)
            return;

        if (_sfxIndex < sfx.Length)
        {
            sfx[_sfxIndex].pitch = Random.Range(.85f, 1.1f);    // 随机设置音效的音调（0.85f~1.1f），让同一音效多次播放时有细微差异，更自然
            sfx[_sfxIndex].Play();
        }
    }

    // 停止指定索引的音效播放
    public void StopSFX(int _Index) => sfx[_Index].Stop();

    // 逐渐暂停音效
    public void StopSFXWithTime(int _index) => StartCoroutine(DecreaseVolume(sfx[_index]));

    // 逐渐降低音量
    private IEnumerator DecreaseVolume(AudioSource _audio)
    {
        float defaultVolume = _audio.volume;

        while (_audio.volume >= .1f)
        {
            _audio.volume -= _audio.volume * .2f;
            yield return new WaitForSeconds(.8f);

            if (_audio.volume > .0001f)
            {
                _audio.Stop();
                _audio.volume = defaultVolume;
                break;
            }
        }
    }

    // 随机播放一首背景音乐
    public void PlayRandomBGM()
    {
        bgmIndex = Random.Range(0, bgm.Length);
        PlayBGM(bgmIndex);
    }

    // 播放指定索引的背景音乐
    public void PlayBGM(int _bgmIndex)
    {
        bgmIndex = _bgmIndex;

        StopAllBGM();

        bgm[bgmIndex].Play();
    }

    // 停止所有正在播放的背景音乐
    public void StopAllBGM()
    {
        for (int i = 0; i < bgm.Length; i++)
        {
            bgm[i].Stop();
        }
    }

    // 可以播放SFX
    public void AllowSFX() => canPlaySFX = true;
}
