using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player_Controller : MonoBehaviour
{
    public float speed = 12f;
    public float turnspeed;
    public InputAction movements;
    public Vector2 moveinput;
    private Vector3 resetpos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movements.Enable();
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "Scene 1")
            resetpos = new Vector3(-8.9f, 0.2f, -4.6f);
        else if (sceneName == "Scene 2")
            resetpos = new Vector3(0f, 0.2f, -16.21f);

    }

    // Update is called once per frame
    void Update()
    {
        moveinput = movements.ReadValue<Vector2>();

        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveinput.y);

        transform.Rotate(Vector3.up, Time.deltaTime * turnspeed * moveinput.x);
        //transform.Translate(Vector3.right * Time.deltaTime * turnspeed * moveinput.x);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("crash"))
            transform.position = resetpos;
        transform.rotation = Quaternion.identity;
    }
}