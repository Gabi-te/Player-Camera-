
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    private const float YMax = 60f; // limitations
    private const float YMin = -40f;

    
    private float nowX = 0f;
    private float nowY = 15f;

    
    public Transform camTarget;

    public float distance = 5f;
    public float sensitivity = 5f;
    public float smoothSpeed = 10f;


    void LateUpdate()
    {
        
        if (Input.GetMouseButton(1)) // rotates the camera with right mouse click
        {
            nowX += Input.GetAxis("Mouse X") * sensitivity;
            nowY -= Input.GetAxis("Mouse Y") * sensitivity;

            nowY = Mathf.Clamp(nowY, YMin, YMax);
        }



        
        Vector3 direction = new Vector3(0, 0, -distance); // camera positioniing

        Quaternion rotation = Quaternion.Euler(nowY, nowX, 0);

        Vector3 targetPosition = camTarget.position + rotation * direction;




        
        transform.position = Vector3.Lerp( // camera  movement
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        

        Quaternion targetRotation = Quaternion.LookRotation( // camera rotation
            camTarget.position - transform.position
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            smoothSpeed * Time.deltaTime
        );
    }
}


