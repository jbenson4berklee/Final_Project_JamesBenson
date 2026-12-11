using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;


public class SceneController : MonoBehaviour
{
    public static SceneController Instance;
    
    [SerializeField] private GameObject _enemyPrefab;
    
    //Walls To Destroy
    [SerializeField] private GameObject _wall01;
    [SerializeField] private GameObject _wall02;
    [SerializeField] private GameObject _wall03;
    [SerializeField] private GameObject _wall04;
    
    //Imports from CRwLG
    [Header("UI Elements")] 
    private Utilities.GameState _state;
    private float _timer;
    public TextMeshProUGUI TimerGUI;
   
    //audio
    private AudioSource _source;
    [SerializeField] private AudioClip _soundTrack;
    
    //Scoring
    public static int _Score;

    public float Timer
    {
        get => _timer;

        set
        {
            _timer = value;
         
            int minutes = Mathf.FloorToInt(_timer / 60);
            int seconds = Mathf.FloorToInt(_timer % 60);
         
            TimerGUI.text = $"{minutes:00}:{seconds:00}";
        }
    }
    
    public Utilities.GameState State
    {
        get => _state;
        set
        {
            _state = value;
            _pauseUI.enabled = State == Utilities.GameState.Pause;
            _winUI.enabled = State == Utilities.GameState.Win;
        }
    }
    
    [SerializeField] private TMP_Text _pauseUI;
    [SerializeField] private TMP_Text _winUI;
    [SerializeField] private GameObject _uiPanel;
    //Look and edit 

    public static int _level = 0;
    //private static string sceneName = "Stage_BasicTraining";
    //private Scene targetScene = SceneManager.GetSceneByName(sceneName);
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
        _source = GetComponent<AudioSource>();
        
    }
    
    void Start()
    {
        ResetScore();
        State = Utilities.GameState.Play;
        _source.clip = _soundTrack;
        _source.loop = true;
        _source.Play();
        
        _uiPanel.SetActive(true);
        
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            State = State == Utilities.GameState.Play ? 
                Utilities.GameState.Pause : 
                Utilities.GameState.Play;
        }
        
        if (Input.GetKeyDown(KeyCode.R))
        {
            //another youtube inspired piece of code for restarting runs
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        if (Input.GetKeyUp(KeyCode.R))
        {
            State = Utilities.GameState.Play;
        }
        //Edits are happening here, make sure to look back if too lost
        //turning enemy count into score count
        if (State == Utilities.GameState.Play && _Score >= 4)
        {
            Timer += Time.deltaTime;
            //Something about starting the timer
        }

        if (_Score == 4)
        {
            _level++;
            Destroy(_wall01);
        }

        if (_Score == 12)
        {
            _level++;
            Destroy(_wall02);
        }
        
        if (_Score == 20)
        {
            _level++;
            Destroy(_wall03);
        }
        
        if (_Score == 30)
        {
            _level++;
            Destroy(_wall04);
        }
        
        if (State == Utilities.GameState.Win)
        {
            Time.timeScale = 0;
        }
    }
    
    void ResetScore()
    {
        _Score = 0;
        _level = 0;
    }
}