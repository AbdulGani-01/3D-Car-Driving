using UnityEngine;

public class Car_NPC : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.forward * 4f * Time.deltaTime;

        if (transform.position.z >= 45.5f)
        {
            transform.position = transform.position + new Vector3(0f, 0f, -0.1f);
            transform.rotation = Quaternion.Euler(0, 90, 0);
        }

        else if (transform.position.x >= 45.5f)
        {
            transform.position = transform.position + new Vector3(-0.1f, 0f, 0f);
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }

        else if (transform.position.z <= -68.4f)
        {
            transform.position = transform.position + new Vector3(0f, 0f, 0.1f);
            transform.rotation = Quaternion.Euler(0, 270, 0);
        }
        
        else if (transform.position.x <= -67.7f)
        {
            transform.position = transform.position + new Vector3(0.1f, 0f, 0f);
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }
}
