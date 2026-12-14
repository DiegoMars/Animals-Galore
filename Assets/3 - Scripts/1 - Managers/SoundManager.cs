using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance {get; set;}

    [Header("Clips")]
    public AudioClip Attack;
    public AudioClip Death;
    public AudioClip UnitCreated;
    public AudioClip Harvest;
    public AudioClip Deposit;
    public AudioClip BuildingPlaced;
    
    [Header("Distance")]
    [SerializeField] private float fullVolumeDistance = 35f;
    [SerializeField] private float silentDistance = 70f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void Play(AudioClip clip, Vector3 position, float volume = 1f)
    {
        if (clip == null)
            return;
        
        GameObject soundObject = new GameObject("Sound");
        soundObject.transform.position = position;

        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.pitch = Random.Range(0.9f, 1.1f);
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = fullVolumeDistance;
        source.maxDistance = silentDistance;
        source.Play();

        Destroy(soundObject, clip.length / source.pitch);
    }
}