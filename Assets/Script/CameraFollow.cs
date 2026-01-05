using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public Transform car;

    private Vector3 carCameraVector3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        carCameraVector3 = car.transform.position - transform.position;

    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = car.transform.position - car.transform.rotation * carCameraVector3;

        transform.LookAt(car);
    }
}
