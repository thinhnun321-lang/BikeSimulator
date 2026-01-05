using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;



public class GameManager : MonoBehaviour

{
   // [SerializeField] 
    private static GameManager _instance;
    // Gamemanager
    public static GameManager Instance => _instance;
    public GameObject Player;

    private int playerScore;

    public UnityEvent<int> updateScore_GM; // khai bao ham trigger

    public Player playerControl;

    // Button in gameplay

    [SerializeField] private Button Exit, Pause, Resume;

    // PlayTime
    public int timePlay = 120;
    public Text textCountdownTimePlay;
    public int delayGameStart = 5;
    //Out of time
    public Text textoutOfTimePlay;
    public Text textEndScore;
    public Text textCountdownStart;

    // playsound start  
    private void Awake()
    {
        _instance = this;
    }
    private void Start()
    {
        Pause.onClick.AddListener(PauseGame);
        Exit.onClick.AddListener(ExitGame);
        Resume.onClick.AddListener(ResumeGame);
        // playerScore
       playerScore = 0;
        //delay game
       playerControl.enabled = false;
       StartCoroutine(DelayGameStart(delayGameStart));
        // time Play countDown    
    }
    void PauseGame()
    {
        Time.timeScale = 0;
        Pause.GetComponent<Image>().CrossFadeAlpha(0f, 0.3f, true);
        Resume.GetComponent<Image>().CrossFadeAlpha(1f, 0.3f, true);
    }
  
    void ExitGame()
    {
        SceneManager.LoadScene("Start_Scene");       
    }
    void ResumeGame()
    {
        Time.timeScale = 1;
        Pause.GetComponent<Image>().CrossFadeAlpha(1f, 0.3f, true);
        Resume.GetComponent<Image>().CrossFadeAlpha(0f, 0.3f, true);
    }

    public void addScore( int score)
    {
        playerScore += score;
        updateScore_GM?.Invoke(playerScore); // goi ham duoc trigger
    }
    IEnumerator DelayGameStart(int seconds)
    {     
        int t = seconds;       
        while (t > 0)
        {
            textCountdownStart.text = t.ToString();
            yield return new WaitForSeconds(1f);
            t--;
            // play countdown sound
            SoundManager.Instance.PlaySoundCountDownStart();
        }
        Time.timeScale = 1;
        textCountdownStart.text = "START!";
        yield return new WaitForSeconds(1f);
        textCountdownStart.text = "";

        // Start Game
        StarGame();
    }
   void StarGame()
    {
        playerControl.enabled = true;
       StartCoroutine(TimePlayCountDown(timePlay));
    }

    IEnumerator TimePlayCountDown(int second)
    {
      int  i = second;
        while (i>0)
        {
            textCountdownTimePlay.text = i.ToString() + "s";  
            yield return new WaitForSeconds(1f); // đợi 1s mỗi vòng
            i--;
        }
        OutofTime();
        Invoke(nameof(ExitGame), 3f);       
    }
  void OutofTime()
    {
        textEndScore.text = $"YOUR SCORE: {playerScore}";
        textoutOfTimePlay.text = "OUTofTIME";
    }
    public void ComeTarget()
    {
        textEndScore.text = $"YOUR SCORE: {playerScore}";
    }

}
