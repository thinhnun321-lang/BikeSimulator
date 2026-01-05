using UnityEngine;


[RequireComponent(typeof(Animation))]
public class ArmatureMController : MonoBehaviour
{
    private Animator m_Animator;

    //target
    [Header("IK Target")]
    public Transform righthandTarget;
    public Transform leftHandTarget;


    [Range(0f, 1f)] 
    public float ikWeight = 1f;


    private void Awake()
    {
        m_Animator = GetComponent<Animator>();

    }


    private void OnAnimatorIK(int layerIndex)
    {
        if (m_Animator != null) return;

        // range weight
        //tay phai
        m_Animator.SetIKPositionWeight(AvatarIKGoal.RightHand, ikWeight);
        m_Animator.SetIKRotationWeight(AvatarIKGoal.RightHand, ikWeight);
        //tay trai
        m_Animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, ikWeight);
        m_Animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, ikWeight);


        // set Target
        //tay phai
        m_Animator.SetIKPosition(AvatarIKGoal.RightHand, righthandTarget.position);
        m_Animator.SetIKRotation(AvatarIKGoal.RightHand, righthandTarget.rotation);
        //tay trai
        m_Animator.SetIKPosition(AvatarIKGoal.RightHand, leftHandTarget.position);
        m_Animator.SetIKRotation(AvatarIKGoal.RightHand, leftHandTarget.rotation);

    }


}
