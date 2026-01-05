
using UnityEngine;
using UnityEngine.UI;



    [RequireComponent(typeof(Text))]
    public class TextScore : MonoBehaviour
    {
        private Text _textScore;

     

        private void Awake()
        {
            _textScore = GetComponent<Text>();
        }

        private void Start()
        {
            UpdateScore(0);
        }

    private void OnEnable()
    {
        GameManager.Instance.updateScore_GM.AddListener(UpdateScore); 
    }

    private void UpdateScore(int playerScore)  // ham duoc trigger thuc thi
        {
            _textScore.text = $"SCORE: {playerScore}";
   
    }

    private void OnDisable()
    {
        GameManager.Instance.updateScore_GM.RemoveListener(UpdateScore);
    }
}

