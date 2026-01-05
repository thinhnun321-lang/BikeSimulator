using UnityEngine;




public class Item : MonoBehaviour
{
    [SerializeField] private int itemScore;

    public float floatSpeed = 2f;
    public float floatHeight = 0.5f;

    public float rotateSpeed = -60f;

    // sound

  

   
    //effect

    public GameObject effectPrefab;

    private GameObject effectInstance;

    public GameObject destroyEffectPrefab;

    float startY;

    bool triggered = false;


   
    void Start()
    {
        startY = transform.position.y;

        // effect
        effectInstance = Instantiate(
           effectPrefab,
           transform.position,
           Quaternion.identity,
           transform   //  làm con của nhân vật
       );

    }

    void Update()
    {

        // item
        float newY = startY + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
      
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.gameObject.CompareTag("Player"))
        {

            GameManager.Instance.addScore(itemScore);

            //
            triggered = true;

            //
            
            GameObject.Destroy(gameObject);
        }
       
    }

   

    public void StopEffect()
    {
        if (effectInstance != null)
        {
            ParticleSystem ps = effectInstance.GetComponent<ParticleSystem>();
            ps.Stop();
        }   
    }

    void OnDestroy()
    {
        if (!Application.isPlaying) return; 

        if (destroyEffectPrefab == null) return;

        if (gameObject.scene.isLoaded)
        {
            Instantiate(destroyEffectPrefab, transform.position, transform.rotation);
        }
    }
}


