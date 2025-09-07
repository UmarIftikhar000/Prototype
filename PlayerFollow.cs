using UnityEngine;

public class PlayerFollow : MonoBehaviour
{
    public GameObject player; 

       // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        //Offset the Camera and keep following the player movement
        transform.position = player.transform.position + new Vector3(0, 7, -11);
    }
}