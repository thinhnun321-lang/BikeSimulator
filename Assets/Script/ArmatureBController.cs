
using UnityEngine;


[RequireComponent(typeof(Animator))]
public class ArmatureBController : MonoBehaviour
{
    public SerialToVirtualInputWrapper inputWrapper;

    private Animator bike_Animator;

    //
    [SerializeField] private Transform Hand_Control;
   
    float lastH;
    //
    public static float speed;
    public static bool isRide = false;

    void Awake()
    {
        bike_Animator = GetComponent<Animator>();
    }

    private void Start()
    {
        lastH = 0f;
    }


    void Update()
    {
       float t = inputWrapper.GetAxis("t");
        //float t = Input.GetAxis("Jump");

        float v = inputWrapper.GetAxis("Vertical");
        //float v = Input.GetAxis("Vertical");
    
        speed = v*3;
        if (speed > 0f && t == 0f)
        {
            isRide = true;
        }
        else
        {
            isRide = false;
        }

        bike_Animator.SetFloat("Speed", speed);
        bike_Animator.SetBool("isRide", isRide);

        //
        float h = inputWrapper.GetAxis("Horizontal");
        //float h = Input.GetAxis("Horizontal");
        HandControlRotate(h);
    }
  

    void HandControlRotate(float inputH)
    {
        float deltaH = lastH - inputH;
        float Rot = deltaH * 45f;
        lastH = inputH;
        Hand_Control.transform.Rotate(0f, Rot, 0f);
    }
}


