using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class StartGame : MonoBehaviour
{

    [SerializeField] private Button Map1, Map2, Map3;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        Map1.onClick.AddListener(() =>
        {
            LoadMap(1);
        });

        Map2.onClick.AddListener(() =>
        {
            LoadMap(2);
        });

        Map3.onClick.AddListener(() =>
        {
            LoadMap(3);
        });
    }


    private void LoadMap( int map)
    {

        SceneManager.LoadScene("Lesson8_MainScens");
        SceneManager.LoadScene($"Environment{map}", LoadSceneMode.Additive);

        //Debug.Log(map);
       
    }

   
}
