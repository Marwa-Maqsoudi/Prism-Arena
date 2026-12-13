using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip shotClip;
    [SerializeField] private AudioClip impactClip;
    [SerializeField] private AudioClip roundEndClip;
    [SerializeField, Range(0f, 1f)] private float volume = 0.8f;

    private void Awake()
    {
        Instance = this;
        if (source == null) source = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        Gun.Fired += PlayShot;
        Target.Hit += OnTargetHit;
    }

    private void OnDisable()
    {
        Gun.Fired -= PlayShot;
        Target.Hit -= OnTargetHit;
    }

    private void OnTargetHit(Target target) => PlayImpact();

    public void PlayShot() => Play(shotClip);
    public void PlayImpact() => Play(impactClip);
    public void PlayRoundEnd() => Play(roundEndClip);

    private void Play(AudioClip clip)
    {
        if (clip != null && source != null) source.PlayOneShot(clip, volume);
    }
}