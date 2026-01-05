
using System.Drawing.Text;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent (typeof(AudioSource))]
public class Player : MonoBehaviour
{
    // cam bien
    public SerialToVirtualInputWrapper inputWrapper;
  

    public float BreakStrengt = 10f; // luc phanh
    private float save_Vel;
    public float smoothVelocity; // gia tri van toc cua nhan vat sau khi sommth 
    public float rotateSpeed ; // toc do xoay huong di
    public float increase_Vel = 10f; // toc do khi duoc tang toc


   

    // va cham
    bool isImpact = false;
    public float minPush = 2f; // khoảng đẩy ra tối thiểu mỗi lần
    public float pushDistance = 2f;  // khoảng đẩy ra đủ lớn để thoát chạm
    private bool isUpSpeed = false; // tang toc

    // State air/landing
    public LayerMask layerMask;
    bool isLanding = false;
    public float checkDistance = 0.5f;
    private float jump_Vel = 0f;
    

    // infor game
    float uiTimer = 0;
    Vector3 lastPosif; // vi tri nhan vat o frame truoc
    float speed; // toc do trong game
    public Text textSpeed;
    float totalDistance; // tong quang duong di duoc
    public Text textTotalDistance;

    // playsound item
    public AudioSource audioItem;
    public AudioClip clip;

    // Material
    [SerializeField] private ScriptableRendererFeature effectFullMaterial;

    /*
    // Axxis in ra man hinh
 
    public Text textAxisH;
    public Text textAxisV;
    public Text textAxisT;   
    */

    private void Awake()
    {
        audioItem = GetComponent<AudioSource>();
       
    }
    private void Start()
    {  
        lastPosif = transform.position;
        save_Vel = smoothVelocity;
        increase_Vel = save_Vel + 10f;
        isUpSpeed = false;
    }

    void Update()
    {
                                                                    // input cam bien toc do va phanh
       float t = inputWrapper.GetAxis("t");
         //float t = Input.GetAxis("Jump");

        float v = inputWrapper.GetAxis("Vertical");
        // float v = Input.GetAxis("Vertical");

        isLanding = Physics.Raycast(transform.position, Vector3.down, checkDistance, layerMask);
        //Debug.DrawRay(transform.position, Vector3.down * checkDistance, Color.red);
        if (!isLanding)
        {
            jump_Vel = smoothVelocity;
            t = 0f;
            v = 0.5f;
            var Ver_y = jump_Vel * Vector3.up * Time.deltaTime;
            Ver_y.y = Mathf.MoveTowards(Ver_y.y, 0f, 100f * Time.deltaTime);
            transform.Translate(Ver_y);
          
        }
        else
        {
            jump_Vel = 0f;
        }

        if (t > 0) // phanh
        {
            v = Mathf.MoveTowards(v, 0f, Time.deltaTime);
            smoothVelocity = Mathf.MoveTowards(smoothVelocity, 0f, BreakStrengt * Time.deltaTime);
        }
        else // ko phanh, va cham van toc = 0, thoat khoi va cham van toc tang dan -> savesmoothVel.
        {
            if (isImpact == true)
            {
                smoothVelocity = 0f;
            }
            else if (isImpact == false && smoothVelocity < save_Vel)
            {
                smoothVelocity = Mathf.MoveTowards(smoothVelocity, save_Vel, 8f * Time.deltaTime);

            }
            else if (isUpSpeed && smoothVelocity > save_Vel + 1)
            {
                smoothVelocity = Mathf.MoveTowards(smoothVelocity, save_Vel, 3f * Time.deltaTime);

            }
            else
            {
                smoothVelocity = save_Vel;     
                isUpSpeed = false;              
                IsOnFullMaterial(isUpSpeed);
            }
        }

        Debug.Log(smoothVelocity);
        Vector3 Ver_z = v * Vector3.forward * smoothVelocity * Time.deltaTime;                              
        transform.Translate(Ver_z);
        
        // input cam bien xoay
        float h = inputWrapper.GetAxis("Horizontal");
      // float h = Input.GetAxis("Horizontal");     
        var Hor = h * Vector3.up * rotateSpeed * Time.deltaTime;
        transform.Rotate(Hor);
            
        /*
        // axis ra man hinh

      textAxisV.text = $"AxisV: {(v).ToString()}";      
      textAxisH.text = $"AxisH: {(h).ToString()}";
      textAxisT.text = $"AxisT: {(t).ToString()}";
      */
        // can bang nhan vat
        Balence();
        // tinh van toc, quang duong
        GetInforRace();
    }    

    private void Balence()
    {
        // xoay dan ve huong thang dung
        Quaternion targetRotationbl = Quaternion.Euler( 0f, transform.eulerAngles.y, 0f );

        transform.rotation = Quaternion.Slerp( transform.rotation, targetRotationbl, Time.deltaTime * 90f);
    }
    private void GetInforRace()
    {
        Vector3 delta = transform.position - lastPosif;
        speed = delta.magnitude  / Time.deltaTime;   // m/s

        // tinh quang duong di duoc
        totalDistance += delta.magnitude;   // m

        // update UI moi 0.1s
        uiTimer += Time.deltaTime;
        if (uiTimer > 0.1f)
        {
            // in ra van toc 
            textSpeed.text = $"Speed: {(speed * 3.6f).ToString("f1")}" + "Km/h";

            // in ra quang duong
            textTotalDistance.text = $"Distance: {(totalDistance / 1000).ToString("f1")}" + "Km";

            uiTimer = 0;
        }
       // Debug.Log("inra" + saveSmoothSpeed);
        // dat lai gia tri
        lastPosif = transform.position;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Track"))
        {
            isImpact = true;
        
            if (collision.contactCount == 0) return;

            // Lấy contact đầu tiên
            ContactPoint cp = collision.contacts[0];

            // Normal của mặt va chạm
            Vector3 n = cp.normal;

            // Đẩy xe ra khỏi collider theo hướng normal
            transform.position += n * pushDistance;
        }

        if (collision.gameObject.CompareTag("UpSpeed"))
        {
            UpSpeed();        
        }
    }
    
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Track"))
        {
            isImpact = true;
          
            // Không đẩy nếu collider quá nhỏ hoặc không có contact
            if (collision.contactCount == 0) return;

            // Lấy điểm chạm đầu tiên
            ContactPoint cp = collision.contacts[0];

            // Normal của mặt va chạm (hướng đẩy ra)
            Vector3 n = cp.normal;

            // Vị trí xe
            Vector3 pos = transform.position;

            // Khoảng cách xe đang chèn vào (penetration fix)
            float penetration = Mathf.Abs(Vector3.Dot(n, cp.point - pos));

            // Nếu còn nằm sát collider → đẩy ra 1 khoảng lớn hơn
            if (penetration < minPush)
            {
                Vector3 push = n * (minPush - penetration);
                transform.position += push;     // đẩy ra ngay lập tức
            }
        }       
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Track"))
        {
            isImpact = false;           
            smoothVelocity = 0f;
        }

    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Item"))
        {
         audioItem.PlayOneShot(clip);
        }

        if (other.gameObject.CompareTag("UpSpeed"))
        {
            UpSpeed();
        }
    }

    private void UpSpeed()
    {
        isUpSpeed = true;
        smoothVelocity = increase_Vel;
        IsOnFullMaterial(isUpSpeed);
    }

    void IsOnFullMaterial(bool ison_Mat )
    {
        if (effectFullMaterial != null) 
        {
            effectFullMaterial.SetActive(ison_Mat);
        }
    }

}