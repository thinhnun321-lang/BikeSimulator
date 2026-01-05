using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class Target : MonoBehaviour
{ 
    public Text textCONGRATULATION;   

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {       
            textCONGRATULATION.text = "CONGRATULATION";

            //

            GameManager.Instance.ComeTarget();
            Invoke(nameof(EndGame), 3f);
          
        }
    }

    private void EndGame()
    {
        SceneManager.LoadScene("Start_Scene");

    }
}
