using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 8f;
    public float turnSpeed;
    public float horizontalInput;
    public float verticalInput;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");


        //We'll move the vehicle forward and left or right
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
        transform.Translate(Vector3.right * Time.deltaTime * turnSpeed * horizontalInput);

                
        
    }
}
