using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);

        bgmSource = gameObject.GetComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>();

        sfxSource.volume = .5f;

        Initialize();
    }

    private AudioSource bgmSource, sfxSource;
    private AudioClip[] winClips;
    private AudioClip button;

    private void Initialize()
    {
        winClips = Resources.LoadAll<AudioClip>("SFX/Win");
        button = Resources.Load<AudioClip>("SFX/SFX_TABLETOPGAME_UI_Button_Click_Close_001");
    }

    public void ButtonPress()
    {
        sfxSource.PlayOneShot(button);
    }

    public void Win()
    {
        sfxSource.PlayOneShot(winClips[Random.Range(0, winClips.Length)]);
    }
}
