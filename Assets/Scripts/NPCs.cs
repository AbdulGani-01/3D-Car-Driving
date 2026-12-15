using UnityEngine;

public class NPCs : MonoBehaviour
{
    public float speed = 5f;
    public float distance = 14f;
    public float travelled = 0f;


    void Start()
    {
        //transform.position = new Vector3(11f, 0.4f, 11f);
        //transform.rotation = Quaternion.identity;
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;

        float move = speed * Time.deltaTime;
        transform.position += transform.forward * move;
        travelled += move;

        if (travelled >= distance)
        {
            transform.Rotate(0f, 90f, 0f);
            travelled = 0f;
        }

        //if (transform.position.z >= 25f)
        //{
        //    Debug.Log("reached");
        //    transform.position += new Vector3(0, 0, -0.1f);
        //    transform.rotation = Quaternion.Euler(0, 90, 0);
        //}
        //else if (transform.position.z <= 11f)
        //{
        //    Debug.Log("reached");
        //    transform.position += new Vector3(0, 0, 0.1f);
        //    transform.rotation = Quaternion.Euler(0, -90, 0);
        //}
        //else if (transform.position.x <= 11f)
        //{
        //    Debug.Log("reached");
        //    transform.position += new Vector3(0.1f, 0, 0);
        //    transform.rotation = Quaternion.Euler(0, 0, 0);
        //}
        //else if (transform.position.x >= 25f)
        //{
        //    Debug.Log("reached");
        //    transform.position += new Vector3(-0.1f, 0, 0);
        //    transform.rotation = Quaternion.Euler(0, 180, 0);
        //}

        Vector3 rot = transform.eulerAngles;
        if (rot.x > 1f && rot.x < 359f)
            rot.x = 0f;

        if (rot.z > 1f && rot.z < 359f)
            rot.z = 0f;

        transform.eulerAngles = rot;
    }
}
