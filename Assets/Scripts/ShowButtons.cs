using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;

public class ShowButtons : MonoBehaviour
{
    [Header("Pokemon Data")]
    public PokemonData scytherData;
    public PokemonData snorlaxData;
    public PokemonData mewtwoData;
    
    [Header("Scene Management")]
    public string battleSceneName = "ARScene2";
    
    [Header("Hop Settings")]
    public float hopHeight = 0.5f;
    public float hopDuration = 0.3f;
    public int numberOfHops = 3;
    
    [Header("Typewriter Effect Settings")]
    public float typewriterSpeed = 0.05f;
    public bool useTypewriterEffect = true;
    
    [Header("Background Music")]
    public AudioClip backgroundMusic; // Assign your music clip here
    public float musicVolume = 0.5f; // Volume level (0-1)
    public bool playMusicOnStart = true;
    public bool loopMusic = true;
    
    // We'll find everything automatically
    private GameObject scanningPanel;
    private GameObject buttonsPanel;
    private GameObject originsPanel;
    private GameObject typesPanel;
    private GameObject quizPanel;
    
    private TMP_Text pokemonNameText;
    private TMP_Text originsTitleText;
    private TMP_Text originsContentText;
    private TMP_Text typesTitleText;
    private TMP_Text typesContentText;
    private TMP_Text quizQuestionText;
    private TMP_Text quizProgressText;
    private TMP_Text quizResultText;
    private TMP_Text[] quizAnswerTexts = new TMP_Text[4];
    private Button quizNextButton;
    
    // Button references
    private Button originsButton;
    private Button typeButton;
    private Button quizButton;
    private Button battleModeButton;
    private Button backButton;
    
    // Back buttons in each panel
    private Button originsBackButton;
    private Button typesBackButton;
    private Button quizBackButton;

    // Quiz answer buttons
    private Button[] quizAnswerButtons = new Button[4];
    
    // Typewriter coroutine tracking
    private Coroutine currentTypewriterCoroutine;
    private string fullOriginsText = "";
    private string fullTypesText = "";
    
    // Audio components
    private AudioSource audioSource;
    private static bool musicStarted = false; // Static to persist across scenes
    
    private Dictionary<string, string> pokemonNameMap = new Dictionary<string, string>()
    {
        {"ImageTarget_Snorlax", "SNORLAX"},
        {"ImageTarget_Scyther", "SCYTHER"},
        {"ImageTarget_Mewtwo", "MEWTWO"}
    };
    
    private string scannedCardName = "";
    private PokemonData currentPokemonData;
    private int currentQuestionIndex = 0;
    private int correctAnswers = 0;

    void Awake()
    {
        // Ensure this GameObject persists across scenes if you want continuous music
        // Uncomment the line below if you want music to continue between scenes
        // DontDestroyOnLoad(gameObject);
        
        SetupAudioSource();
    }

    void Start()
    {
        Debug.Log("ShowButtons: Start called");
        
        // Find everything by name
        FindAllUIElements();
        
        // Initialize panels
        if (scanningPanel != null)
        {
            scanningPanel.SetActive(true);
            Debug.Log("ScanningPanel activated");
        }
        else
        {
            Debug.LogError("ScanningPanel is NULL!");
        }
        
        if (buttonsPanel != null) buttonsPanel.SetActive(false);
        else Debug.LogError("buttonsPanel is NULL!");
        
        if (originsPanel != null) originsPanel.SetActive(false);
        else Debug.LogError("OriginsPanel is NULL!");
        
        if (typesPanel != null) typesPanel.SetActive(false);
        else Debug.LogError("TypesPanel is NULL!");
        
        if (quizPanel != null) quizPanel.SetActive(false);
        else Debug.LogError("QuizPanel is NULL!");
        
        // Play background music if enabled
        if (playMusicOnStart && backgroundMusic != null && !musicStarted)
        {
            PlayBackgroundMusic();
            musicStarted = true;
        }
        
        Debug.Log("ShowButtons: UI initialized");
    }

    // ===== AUDIO METHODS =====
    private void SetupAudioSource()
    {
        // Get or add AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Configure AudioSource for background music
        audioSource.clip = backgroundMusic;
        audioSource.volume = musicVolume;
        audioSource.loop = loopMusic;
        audioSource.playOnAwake = false;
    }

    public void PlayBackgroundMusic()
    {
        if (backgroundMusic != null && audioSource != null)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
                Debug.Log("Background music started");
            }
        }
        else
        {
            Debug.LogWarning("Cannot play background music - audio clip or source missing!");
        }
    }

    public void StopBackgroundMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
            Debug.Log("Background music stopped");
        }
    }

    public void PauseBackgroundMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Pause();
            Debug.Log("Background music paused");
        }
    }

    public void ResumeBackgroundMusic()
    {
        if (audioSource != null && !audioSource.isPlaying && audioSource.clip != null)
        {
            audioSource.Play();
            Debug.Log("Background music resumed");
        }
    }

    public void SetMusicVolume(float volume)
    {
        if (audioSource != null)
        {
            musicVolume = Mathf.Clamp(volume, 0f, 1f);
            audioSource.volume = musicVolume;
            Debug.Log($"Music volume set to: {musicVolume}");
        }
    }

    public void ToggleMusic()
    {
        if (audioSource != null)
        {
            if (audioSource.isPlaying)
            {
                StopBackgroundMusic();
            }
            else if (backgroundMusic != null)
            {
                PlayBackgroundMusic();
            }
        }
    }

    // ===== UI ELEMENT FINDING METHODS (all the original ones remain the same) =====
    private void FindAllUIElements()
    {
        Debug.Log("=== FINDING UI ELEMENTS ===");
        
        scanningPanel = FindUIGameObject("ScanningCanvas");
        buttonsPanel = FindUIGameObject("buttonsPanel");
        originsPanel = FindUIGameObject("OriginsPanel");
        typesPanel = FindUIGameObject("TypesPanel");
        quizPanel = FindUIGameObject("QuizPanel");

        if (buttonsPanel == null) buttonsPanel = FindUIGameObject("ButtonsPanel");
        if (originsPanel == null) originsPanel = FindUIGameObject("Origins Panel");
        if (typesPanel == null) typesPanel = FindUIGameObject("Types Panel");
        if (quizPanel == null) quizPanel = FindUIGameObject("Quiz Panel");

        FindElementsInButtonsPanel();
        FindTextElementsInPanels();
        FindBackButtonsInPanels();
        FindQuizAnswerButtons();

        Debug.Log($"ScanningCanvas found: {scanningPanel != null}");
        Debug.Log($"buttonsPanel found: {buttonsPanel != null}");
        Debug.Log($"OriginsPanel found: {originsPanel != null}");
        Debug.Log($"TypesPanel found: {typesPanel != null}");
        Debug.Log($"QuizPanel found: {quizPanel != null}");
        
        Debug.Log($"pokemonNameText found: {pokemonNameText != null}");
        Debug.Log($"OriginsButton found: {originsButton != null}");
        Debug.Log($"TypeButton found: {typeButton != null}");
        Debug.Log($"QuizButton found: {quizButton != null}");
        Debug.Log($"BattleModeButton found: {battleModeButton != null}");
        Debug.Log($"BackButton found: {backButton != null}");

        Debug.Log("=== UI ELEMENTS SEARCH COMPLETE ===");
    }

    private GameObject FindUIGameObject(string name)
    {
        GameObject obj = GameObject.Find(name);
        
        if (obj == null)
        {
            Canvas[] canvases = FindObjectsOfType<Canvas>(true);
            foreach (Canvas canvas in canvases)
            {
                Transform found = canvas.transform.Find(name);
                if (found != null)
                {
                    obj = found.gameObject;
                    Debug.Log($"Found '{name}' in canvas: {canvas.name}");
                    break;
                }
                
                found = FindChildRecursive(canvas.transform, name);
                if (found != null)
                {
                    obj = found.gameObject;
                    Debug.Log($"Found '{name}' recursively in canvas: {canvas.name}");
                    break;
                }
            }
        }
        
        if (obj == null)
        {
            Debug.LogWarning($"UI GameObject '{name}' not found!");
        }
        else
        {
            Debug.Log($"Successfully found: {name}");
        }
        
        return obj;
    }

    private Transform FindChildRecursive(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name)
                return child;
                
            Transform result = FindChildRecursive(child, name);
            if (result != null)
                return result;
        }
        return null;
    }

    private void FindElementsInButtonsPanel()
    {
        if (buttonsPanel != null)
        {
            Debug.Log("=== SEARCHING INSIDE BUTTONS PANEL ===");
            
            TMP_Text[] allTexts = buttonsPanel.GetComponentsInChildren<TMP_Text>(true);
            Button[] allButtons = buttonsPanel.GetComponentsInChildren<Button>(true);
            
            Debug.Log($"Found {allButtons.Length} buttons in ButtonsPanel:");
            foreach (Button button in allButtons)
            {
                Debug.Log($"  - Button: '{button.name}'");
            }
            
            Debug.Log($"Found {allTexts.Length} text elements in ButtonsPanel:");
            foreach (TMP_Text text in allTexts)
            {
                Debug.Log($"  - Text: '{text.name}' = '{text.text}'");
                if (text.name == "pokemonNameText" || text.name == "PokemonNameText")
                {
                    pokemonNameText = text;
                    Debug.Log($"Found pokemonNameText via GetComponentsInChildren: {text.name}");
                }
            }
            
            foreach (Button button in allButtons)
            {
                Debug.Log($"Processing button: {button.name}");
                switch (button.name)
                {
                    case "OriginsButton":
                    case "Origins Button":
                        originsButton = button;
                        Debug.Log($"✅ SET AS OriginsButton: {button.name}");
                        break;
                    case "TypeButton":
                    case "Type Button":
                    case "TypesButton":
                        typeButton = button;
                        Debug.Log($"SET AS TypeButton: {button.name}");
                        break;
                    case "QuizButton":
                    case "Quiz Button":
                        quizButton = button;
                        Debug.Log($"SET AS QuizButton: {button.name}");
                        break;
                    case "BattleModeButton":
                    case "BattleMode Button":
                    case "BattleButton":
                    case "Battle Button":
                        battleModeButton = button;
                        Debug.Log($"🎯 SET AS BattleModeButton: {button.name}");
                        break;
                    case "BackButton":
                    case "Back Button":
                        backButton = button;
                        Debug.Log($"SET AS BackButton: {button.name}");
                        break;
                }
            }
            
            if (pokemonNameText == null)
            {
                Transform nameText = buttonsPanel.transform.Find("pokemonNameText");
                if (nameText == null) nameText = buttonsPanel.transform.Find("PokemonNameText");
                if (nameText != null)
                {
                    pokemonNameText = nameText.GetComponent<TMP_Text>();
                    Debug.Log($"Found pokemonNameText via transform.Find: {pokemonNameText != null}");
                }
            }
            
            if (originsButton == null)
            {
                Debug.Log("Trying to find OriginsButton via direct search...");
                Transform originsBtn = buttonsPanel.transform.Find("OriginsButton");
                if (originsBtn == null) originsBtn = buttonsPanel.transform.Find("Origins Button");
                if (originsBtn != null)
                {
                    originsButton = originsBtn.GetComponent<Button>();
                    Debug.Log($"Found OriginsButton via direct search: {originsButton != null}");
                }
                else
                {
                    Debug.LogError("Could not find OriginsButton via direct search either!");
                }
            }
            
            if (battleModeButton == null)
            {
                Debug.Log("Trying to find BattleModeButton via direct search...");
                Transform battleBtn = buttonsPanel.transform.Find("BattleModeButton");
                if (battleBtn == null) battleBtn = buttonsPanel.transform.Find("BattleMode Button");
                if (battleBtn == null) battleBtn = buttonsPanel.transform.Find("BattleButton");
                if (battleBtn == null) battleBtn = buttonsPanel.transform.Find("Battle Button");
                if (battleBtn != null)
                {
                    battleModeButton = battleBtn.GetComponent<Button>();
                    Debug.Log($"Found BattleModeButton via direct search: {battleModeButton != null}");
                }
                else
                {
                    Debug.LogError("Could not find BattleModeButton via direct search either!");
                }
            }
            
            if (originsButton != null) 
            {
                Debug.Log($"✅ Adding listener to OriginsButton: {originsButton.name}");
                originsButton.onClick.RemoveAllListeners();
                originsButton.onClick.AddListener(OnOriginsButtonClicked);
                Debug.Log("✅ Origins button listener added");
            }
            else
            {
                Debug.LogError("❌ OriginsButton is NULL - cannot add listener!");
                
                Button[] allButtonsAgain = buttonsPanel.GetComponentsInChildren<Button>(true);
                foreach (Button button in allButtonsAgain)
                {
                    if (button.name.ToLower().Contains("origin"))
                    {
                        Debug.Log($"Found potential Origins button: '{button.name}'");
                        originsButton = button;
                        Debug.Log($"✅ SET AS OriginsButton (via contains search): {button.name}");
                        
                        originsButton.onClick.RemoveAllListeners();
                        originsButton.onClick.AddListener(OnOriginsButtonClicked);
                        Debug.Log("✅ Origins button listener added via fallback search");
                        break;
                    }
                }
            }
            
            if (typeButton != null) 
            {
                typeButton.onClick.RemoveAllListeners();
                typeButton.onClick.AddListener(OnTypesButtonClicked);
                Debug.Log("Type button listener added");
            }
            if (quizButton != null) 
            {
                quizButton.onClick.RemoveAllListeners();
                quizButton.onClick.AddListener(OnQuizButtonClicked);
                Debug.Log("Quiz button listener added");
            }
            if (battleModeButton != null) 
            {
                Debug.Log($"🎯 Adding listener to BattleModeButton: {battleModeButton.name}");
                battleModeButton.onClick.RemoveAllListeners();
                battleModeButton.onClick.AddListener(OnBattleModeButtonClicked);
                Debug.Log("🎯 BattleMode button listener added");
            }
            else
            {
                Debug.LogError("❌ BattleModeButton is NULL - cannot add listener!");
                
                Debug.Log("Searching for any button that might be the Battle button...");
                Button[] allButtonsAgain = buttonsPanel.GetComponentsInChildren<Button>(true);
                foreach (Button button in allButtonsAgain)
                {
                    if (button.name.ToLower().Contains("battle"))
                    {
                        Debug.Log($"Found potential Battle button: '{button.name}'");
                        battleModeButton = button;
                        Debug.Log($"🎯 SET AS BattleModeButton (via contains search): {button.name}");
                        
                        battleModeButton.onClick.RemoveAllListeners();
                        battleModeButton.onClick.AddListener(OnBattleModeButtonClicked);
                        Debug.Log("🎯 BattleMode button listener added via fallback search");
                        break;
                    }
                }
            }
            if (backButton != null) 
            {
                backButton.onClick.RemoveAllListeners();
                backButton.onClick.AddListener(OnBackButtonClicked);
                Debug.Log("Back button listener added");
            }
        }
        else
        {
            Debug.LogError("buttonsPanel is NULL - cannot search for elements inside it!");
        }
    }

    private void FindBackButtonsInPanels()
    {
        Debug.Log("=== FINDING BACK BUTTONS IN PANELS ===");

        if (originsPanel != null)
        {
            Button[] originsButtons = originsPanel.GetComponentsInChildren<Button>(true);
            foreach (Button button in originsButtons)
            {
                if (button.name == "BackButton" || button.name == "Back Button" || button.name.Contains("Back"))
                {
                    originsBackButton = button;
                    Debug.Log($"Found Origins back button: {originsBackButton != null}");
                    
                    originsBackButton.onClick.RemoveAllListeners();
                    originsBackButton.onClick.AddListener(OnBackButtonClicked);
                    Debug.Log("Origins back button listener added");
                }
            }
        }

        if (typesPanel != null)
        {
            Button[] typesButtons = typesPanel.GetComponentsInChildren<Button>(true);
            foreach (Button button in typesButtons)
            {
                if (button.name == "BackButton" || button.name == "Back Button" || button.name.Contains("Back"))
                {
                    typesBackButton = button;
                    Debug.Log($"Found Types back button: {typesBackButton != null}");
                    
                    typesBackButton.onClick.RemoveAllListeners();
                    typesBackButton.onClick.AddListener(OnBackButtonClicked);
                    Debug.Log("Types back button listener added");
                }
            }
        }

        if (quizPanel != null)
        {
            Button[] quizButtons = quizPanel.GetComponentsInChildren<Button>(true);
            foreach (Button button in quizButtons)
            {
                if (button.name == "BackButton" || button.name == "Back Button" || button.name.Contains("Back"))
                {
                    quizBackButton = button;
                    Debug.Log($"Found Quiz back button: {quizBackButton != null}");
                    
                    quizBackButton.onClick.RemoveAllListeners();
                    quizBackButton.onClick.AddListener(OnBackButtonClicked);
                    Debug.Log("Quiz back button listener added");
                }
            }
        }
    }

    private void FindQuizAnswerButtons()
    {
        Debug.Log("=== FINDING QUIZ ANSWER BUTTONS ===");

        if (quizPanel != null)
        {
            Button[] allButtons = quizPanel.GetComponentsInChildren<Button>(true);
            Debug.Log($"Found {allButtons.Length} buttons in QuizPanel");
            
            foreach (Button button in allButtons)
            {
                Debug.Log($"QuizPanel button: {button.name}");
                
                if (button.name == "NextButton" || button.name.Contains("Next")) 
                {
                    quizNextButton = button;
                    Debug.Log($"Found NextButton: {quizNextButton != null}");
                    
                    quizNextButton.onClick.RemoveAllListeners();
                    quizNextButton.onClick.AddListener(OnQuizNextButtonClicked);
                    Debug.Log("NextButton listener added");
                }
                
                if (button.name.StartsWith("AnswerButton") || button.name.Contains("Answer"))
                {
                    TMP_Text answerText = button.GetComponentInChildren<TMP_Text>();
                    if (answerText != null)
                    {
                        int answerIndex = -1;
                        
                        if (button.name == "AnswerButton1" || button.name.EndsWith("1") || button.name.Contains("1")) 
                        {
                            answerIndex = 0;
                        }
                        else if (button.name == "AnswerButton2" || button.name.EndsWith("2") || button.name.Contains("2")) 
                        {
                            answerIndex = 1;
                        }
                        else if (button.name == "AnswerButton3" || button.name.EndsWith("3") || button.name.Contains("3")) 
                        {
                            answerIndex = 2;
                        }
                        else if (button.name == "AnswerButton4" || button.name.EndsWith("4") || button.name.Contains("4")) 
                        {
                            answerIndex = 3;
                        }
                        
                        if (answerIndex >= 0 && answerIndex < quizAnswerButtons.Length)
                        {
                            quizAnswerButtons[answerIndex] = button;
                            quizAnswerTexts[answerIndex] = answerText;
                            Debug.Log($"Found AnswerButton{answerIndex + 1}: Button={quizAnswerButtons[answerIndex] != null}, Text={quizAnswerTexts[answerIndex] != null}");
                            
                            button.onClick.RemoveAllListeners();
                            int index = answerIndex;
                            button.onClick.AddListener(() => OnQuizAnswerSelected(index));
                            Debug.Log($"AnswerButton{answerIndex + 1} listener added for index {index}");
                        }
                    }
                }
            }

            for (int i = 0; i < quizAnswerButtons.Length; i++)
            {
                if (quizAnswerButtons[i] == null)
                {
                    Debug.LogWarning($"AnswerButton{i + 1} not found!");
                }
            }
        }
        else
        {
            Debug.LogError("QuizPanel is NULL - cannot find answer buttons!");
        }
    }

    private void FindTextElementsInPanels()
    {
        Debug.Log("=== FINDING TEXT ELEMENTS IN PANELS ===");

        if (originsPanel != null)
        {
            TMP_Text[] originsTexts = originsPanel.GetComponentsInChildren<TMP_Text>(true);
            Debug.Log($"Found {originsTexts.Length} text elements in OriginsPanel");
            
            foreach (TMP_Text text in originsTexts)
            {
                Debug.Log($"OriginsPanel text: {text.name} - '{text.text}' (FontSize: {text.fontSize})");
                
                if (text.name == "OriginsTitleText" || text.name == "TitleText") 
                {
                    originsTitleText = text;
                    Debug.Log($"SET AS OriginsTitleText: {text.name}");
                }
                if (text.name == "OriginsContentText" || text.name == "ContentText") 
                {
                    originsContentText = text;
                    Debug.Log($"SET AS OriginsContentText: {text.name}");
                }
            }

            if (originsTitleText == null && originsTexts.Length > 0)
            {
                originsTitleText = originsTexts[0];
                Debug.Log($"FALLBACK: Set first text as OriginsTitleText: {originsTitleText.name}");
            }
            if (originsContentText == null && originsTexts.Length > 1)
            {
                originsContentText = originsTexts[1];
                Debug.Log($"FALLBACK: Set second text as OriginsContentText: {originsContentText.name}");
            }

            Debug.Log($"FINAL - OriginsTitleText: {originsTitleText != null}");
            Debug.Log($"FINAL - OriginsContentText: {originsContentText != null}");
        }
        else
        {
            Debug.LogError("OriginsPanel is null - cannot find text elements");
        }

        if (typesPanel != null)
        {
            TMP_Text[] typesTexts = typesPanel.GetComponentsInChildren<TMP_Text>(true);
            foreach (TMP_Text text in typesTexts)
            {
                if (text.name == "TypesTitleText") 
                {
                    typesTitleText = text;
                    Debug.Log($"Found TypesTitleText: {typesTitleText != null}");
                }
                if (text.name == "TypesContentText") 
                {
                    typesContentText = text;
                    Debug.Log($"Found TypesContentText: {typesContentText != null}");
                }
            }
        }

        if (quizPanel != null)
        {
            TMP_Text[] quizTexts = quizPanel.GetComponentsInChildren<TMP_Text>(true);
            Debug.Log($"Found {quizTexts.Length} text elements in QuizPanel");
            
            foreach (TMP_Text text in quizTexts)
            {
                Debug.Log($"QuizPanel text: {text.name}");
                if (text.name == "QuizQuestionText" || text.name == "QuestionText") 
                {
                    quizQuestionText = text;
                    Debug.Log($"Found QuizQuestionText: {quizQuestionText != null}");
                }
                if (text.name == "QuizProgressText" || text.name == "ProgressText") 
                {
                    quizProgressText = text;
                    Debug.Log($"Found QuizProgressText: {quizProgressText != null}");
                }
                if (text.name == "QuizResultText" || text.name == "ResultText") 
                {
                    quizResultText = text;
                    Debug.Log($"Found QuizResultText: {quizResultText != null}");
                }
            }
        }
    }

    // ===== TYPEWRITER EFFECT COROUTINE =====
    private IEnumerator TypewriterText(TMP_Text textComponent, string fullText)
    {
        if (textComponent == null) yield break;
        
        textComponent.text = "";
        
        foreach (char c in fullText)
        {
            textComponent.text += c;
            
            float delay = typewriterSpeed;
            if (c == '.' || c == '!' || c == '?')
                delay *= 3f;
            else if (c == ',' || c == ';')
                delay *= 2f;
            
            yield return new WaitForSeconds(delay);
        }
        
        Debug.Log("Typewriter effect completed!");
    }

    public void OnCardDetected(string cardName)
    {
        Debug.Log("ShowButtons: OnCardDetected called with: " + cardName);
        
        string displayName = GetDisplayName(cardName);
        scannedCardName = cardName;
        
        SetCurrentPokemonData(displayName);
        
        if (pokemonNameText != null)
        {
            pokemonNameText.text = displayName;
            Debug.Log("Updated Pokemon name text to: " + displayName);
        }
        else
        {
            Debug.LogError("pokemonNameText is NULL - cannot update text!");
        }
        
        if (buttonsPanel != null)
        {
            ShowPanel(buttonsPanel);
        }
        else
        {
            Debug.LogError("buttonsPanel is NULL - cannot show buttons!");
        }
    }

    private void SetCurrentPokemonData(string pokemonName)
    {
        switch (pokemonName.ToUpper())
        {
            case "SCYTHER":
                currentPokemonData = scytherData;
                break;
            case "SNORLAX":
                currentPokemonData = snorlaxData;
                break;
            case "MEWTWO":
                currentPokemonData = mewtwoData;
                break;
            default:
                currentPokemonData = null;
                break;
        }
        
        if (currentPokemonData != null)
        {
            Debug.Log("Set Pokemon data for: " + currentPokemonData.pokemonName);
        }
        else
        {
            Debug.LogError("Failed to set Pokemon data for: " + pokemonName);
        }
    }

    // ===== ORIGINS BUTTON WITH TYPEWRITER EFFECT =====
    public void OnOriginsButtonClicked()
    {
        Debug.Log("🎯 ORIGINS BUTTON CLICKED");
        
        if (currentPokemonData != null && originsPanel != null)
        {
            if (currentTypewriterCoroutine != null)
            {
                StopCoroutine(currentTypewriterCoroutine);
            }
            
            if (originsTitleText != null)
            {
                originsTitleText.text = "ORIGINS - " + currentPokemonData.pokemonName.ToUpper();
            }
            
            if (originsContentText != null)
            {
                fullOriginsText = currentPokemonData.originsInfo;
                
                if (useTypewriterEffect)
                {
                    originsContentText.text = "";
                    currentTypewriterCoroutine = StartCoroutine(TypewriterText(originsContentText, fullOriginsText));
                }
                else
                {
                    originsContentText.text = fullOriginsText;
                }
            }
            
            ShowPanel(originsPanel);
        }
    }

    // ===== TYPES BUTTON WITH TYPEWRITER EFFECT =====
    public void OnTypesButtonClicked()
    {
        Debug.Log("Types button clicked");
        
        if (currentPokemonData != null && typesPanel != null)
        {
            if (currentTypewriterCoroutine != null)
            {
                StopCoroutine(currentTypewriterCoroutine);
            }
            
            if (typesTitleText != null)
            {
                typesTitleText.text = "TYPES - " + currentPokemonData.pokemonName.ToUpper();
            }
            
            if (typesContentText != null)
            {
                fullTypesText = currentPokemonData.typesInfo;
                
                if (useTypewriterEffect)
                {
                    typesContentText.text = "";
                    currentTypewriterCoroutine = StartCoroutine(TypewriterText(typesContentText, fullTypesText));
                }
                else
                {
                    typesContentText.text = fullTypesText;
                }
            }
            
            ShowPanel(typesPanel);
        }
    }

    // ===== BATTLE MODE BUTTON =====
    public void OnBattleModeButtonClicked()
    {
        Debug.Log("🎯 BATTLE MODE BUTTON CLICKED");
        
        if (currentPokemonData != null)
        {
            Debug.Log($"Switching to battle scene with Pokemon: {currentPokemonData.pokemonName}");
            
            PlayerPrefs.SetString("SelectedPokemon", currentPokemonData.pokemonName);
            PlayerPrefs.Save();
            
            // Stop music before switching scenes (optional)
            // StopBackgroundMusic();
            // musicStarted = false;
            
            LoadBattleScene();
        }
        else
        {
            Debug.LogError("Cannot enter battle mode - no Pokemon data available!");
        }
    }

    private void LoadBattleScene()
    {
        if (!string.IsNullOrEmpty(battleSceneName))
        {
            Debug.Log($"Loading battle scene: {battleSceneName}");
            SceneManager.LoadScene(battleSceneName);
        }
        else
        {
            Debug.LogError("Battle scene name is not set!");
        }
    }

    // ===== QUIZ METHODS =====
    public void OnQuizButtonClicked()
    {
        Debug.Log("Quiz button clicked");
        
        if (currentPokemonData != null && quizPanel != null && currentPokemonData.quizQuestions != null && currentPokemonData.quizQuestions.Length > 0)
        {
            currentQuestionIndex = 0;
            correctAnswers = 0;
            if (quizNextButton != null) 
            {
                quizNextButton.gameObject.SetActive(false);
            }
            
            LoadQuizQuestion(currentQuestionIndex);
            ShowPanel(quizPanel);
        }
        else
        {
            Debug.LogError("Cannot show Quiz panel - data or panel missing");
        }
    }

    private void LoadQuizQuestion(int questionIndex)
    {
        if (currentPokemonData.quizQuestions == null || questionIndex >= currentPokemonData.quizQuestions.Length)
            return;
            
        var question = currentPokemonData.quizQuestions[questionIndex];
        
        if (quizQuestionText != null) 
        {
            quizQuestionText.text = question.question;
        }
        if (quizProgressText != null) 
        {
            quizProgressText.text = $"Question {questionIndex + 1}/{currentPokemonData.quizQuestions.Length}";
        }
        if (quizResultText != null) 
        {
            quizResultText.gameObject.SetActive(false);
        }
        
        for (int i = 0; i < quizAnswerButtons.Length && i < question.options.Length; i++)
        {
            if (quizAnswerButtons[i] != null)
            {
                quizAnswerButtons[i].interactable = true;
            }
            
            if (quizAnswerTexts[i] != null)
            {
                quizAnswerTexts[i].text = question.options[i];
            }
        }
    }

    public void OnQuizAnswerSelected(int answerIndex)
    {
        if (currentPokemonData.quizQuestions == null || currentQuestionIndex >= currentPokemonData.quizQuestions.Length)
            return;
            
        var currentQuestion = currentPokemonData.quizQuestions[currentQuestionIndex];
        
        if (quizResultText != null)
        {
            quizResultText.gameObject.SetActive(true);
            if (answerIndex == currentQuestion.correctAnswerIndex)
            {
                quizResultText.text = "CORRECT! 🎉";
                quizResultText.color = Color.green;
                correctAnswers++;
                TriggerHopAnimation();
            }
            else
            {
                quizResultText.text = "WRONG! Correct: " + currentQuestion.options[currentQuestion.correctAnswerIndex];
                quizResultText.color = Color.red;
            }
        }
        
        foreach (var button in quizAnswerButtons)
        {
            if (button != null)
            {
                button.interactable = false;
            }
        }
        
        if (quizNextButton != null)
        {
            bool showNext = currentQuestionIndex < currentPokemonData.quizQuestions.Length - 1;
            quizNextButton.gameObject.SetActive(showNext);
            
            if (!showNext)
            {
                ShowQuizResults();
            }
        }
    }

    public void OnQuizNextButtonClicked()
    {
        currentQuestionIndex++;
        LoadQuizQuestion(currentQuestionIndex);
        if (quizNextButton != null) 
        {
            quizNextButton.gameObject.SetActive(false);
        }
    }

    private void ShowQuizResults()
    {
        if (quizResultText != null)
        {
            quizResultText.text = $"Quiz Complete!\n{correctAnswers}/{currentPokemonData.quizQuestions.Length} Correct";
            quizResultText.color = Color.yellow;
        }
    }

    // ===== HOP ANIMATION =====
    private void TriggerHopAnimation()
    {
        GameObject imageTarget = FindCurrentImageTarget();
        if (imageTarget != null)
        {
            StartCoroutine(HopAnimation(imageTarget));
        }
    }

    private GameObject FindCurrentImageTarget()
    {
        string targetName = scannedCardName;
        if (!targetName.StartsWith("ImageTarget_"))
        {
            targetName = "ImageTarget_" + targetName;
        }
        
        GameObject imageTarget = GameObject.Find(targetName);
        if (imageTarget == null)
        {
            GameObject[] allObjects = FindObjectsOfType<GameObject>();
            foreach (GameObject obj in allObjects)
            {
                if (obj.name.StartsWith("ImageTarget_"))
                {
                    imageTarget = obj;
                    break;
                }
            }
        }
        
        return imageTarget;
    }

    private IEnumerator HopAnimation(GameObject targetToHop)
    {
        if (targetToHop == null) yield break;
        
        Vector3 originalPosition = targetToHop.transform.position;
        int hopsCompleted = 0;
        
        while (hopsCompleted < numberOfHops)
        {
            float elapsedTime = 0f;
            
            while (elapsedTime < hopDuration / 2)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / (hopDuration / 2);
                float height = Mathf.Sin(progress * Mathf.PI) * hopHeight;
                targetToHop.transform.position = originalPosition + Vector3.up * height;
                yield return null;
            }
            
            elapsedTime = 0f;
            while (elapsedTime < hopDuration / 2)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / (hopDuration / 2);
                float height = Mathf.Sin((1 - progress) * Mathf.PI) * hopHeight;
                targetToHop.transform.position = originalPosition + Vector3.up * height;
                yield return null;
            }
            
            hopsCompleted++;
            if (hopsCompleted < numberOfHops)
            {
                yield return new WaitForSeconds(0.1f);
            }
        }
        
        targetToHop.transform.position = originalPosition;
    }

    // ===== BACK BUTTON =====
    public void OnBackButtonClicked()
    {
        Debug.Log("Back button clicked");
        
        if (currentTypewriterCoroutine != null)
        {
            StopCoroutine(currentTypewriterCoroutine);
            currentTypewriterCoroutine = null;
        }
        
        if (originsPanel != null && originsPanel.activeSelf)
        {
            ShowPanel(buttonsPanel);
        }
        else if (typesPanel != null && typesPanel.activeSelf)
        {
            ShowPanel(buttonsPanel);
        }
        else if (quizPanel != null && quizPanel.activeSelf)
        {
            ShowPanel(buttonsPanel);
        }
        else if (buttonsPanel != null && buttonsPanel.activeSelf)
        {
            ShowPanel(scanningPanel);
            currentPokemonData = null;
            scannedCardName = "";
        }
    }

    // ===== PANEL SWITCHING =====
    private void ShowPanel(GameObject panelToShow)
    {
        Debug.Log($"Switching to panel: {panelToShow?.name ?? "NULL"}");
        
        if (scanningPanel != null) scanningPanel.SetActive(panelToShow == scanningPanel);
        if (buttonsPanel != null) buttonsPanel.SetActive(panelToShow == buttonsPanel);
        if (originsPanel != null) originsPanel.SetActive(panelToShow == originsPanel);
        if (typesPanel != null) typesPanel.SetActive(panelToShow == typesPanel);
        if (quizPanel != null) quizPanel.SetActive(panelToShow == quizPanel);
    }

    private string GetDisplayName(string rawName)
    {
        if (pokemonNameMap.ContainsKey(rawName)) return pokemonNameMap[rawName];
        
        string cleanName = rawName;
        if (cleanName.Contains("(Clone)")) cleanName = cleanName.Replace("(Clone)", "").Trim();
        if (cleanName.StartsWith("ImageTarget")) cleanName = cleanName.Replace("ImageTarget", "").Trim();
        if (cleanName.StartsWith("ImageTarget_")) cleanName = cleanName.Replace("ImageTarget_", "").Trim();
        if (string.IsNullOrEmpty(cleanName)) cleanName = rawName;
        
        return cleanName.ToUpper();
    }

    // Cleanup when destroyed (if using DontDestroyOnLoad)
    void OnDestroy()
    {
        if (musicStarted)
        {
            musicStarted = false;
        }
    }
}