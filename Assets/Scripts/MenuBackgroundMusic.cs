using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuBackgroundMusic : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] [Range(0f, 1f)] private float volume = 0.5f;
    [SerializeField] private bool loop = true;
    
    private AudioSource audioSource;
    private static MenuBackgroundMusic instance;
    
    // Array of scene names where music should play
    [SerializeField] private string[] allowedScenes = { "MenuScene", "CreditScene" };
    
    void Awake()
    {
        // Singleton pattern to ensure only one music player exists
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudioSource();
        }
        else
        {
            // If another instance exists, destroy this one
            Destroy(gameObject);
            return;
        }
    }
    
    void Start()
    {
        PlayMusic();
    }
    
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool shouldPlay = false;
        
        // Check if the loaded scene is in our allowed scenes list
        foreach (string sceneName in allowedScenes)
        {
            if (scene.name == sceneName)
            {
                shouldPlay = true;
                break;
            }
        }
        
        if (shouldPlay)
        {
            // If music isn't playing, start it
            if (!IsPlaying)
            {
                PlayMusic();
            }
        }
        else
        {
            // If we're in a scene where music shouldn't play, stop it
            StopMusic();
        }
    }
    
    private void InitializeAudioSource()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = backgroundMusic;
        audioSource.volume = volume;
        audioSource.loop = loop;
        audioSource.playOnAwake = false;
    }
    
    public void PlayMusic()
    {
        if (audioSource != null && backgroundMusic != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
    
    public void StopMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
    
    public void PauseMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Pause();
        }
    }
    
    public void ResumeMusic()
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
    
    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        if (audioSource != null)
        {
            audioSource.volume = volume;
        }
    }
    
    public bool IsPlaying => audioSource != null && audioSource.isPlaying;
    public float CurrentVolume => volume;
    
    // Call this from other scripts if you want to manually destroy the music player
    public void DestroyMusicPlayer()
    {
        StopMusic();
        Destroy(gameObject);
        instance = null;
    }
}