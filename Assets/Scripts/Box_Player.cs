//using UnityEngine;
//using UnityEngine.SceneManagement;

//public class Box_Player : MonoBehaviour
//{
//    public Rigidbody rb;
//    public float speed = 0f;
//    public float turnspeed = 20;
//    private Game_Manager manager;
//    private Vector3 resetpos;

//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {
//        manager = FindFirstObjectByType<Game_Manager>();

//        string sceneName = SceneManager.GetActiveScene().name;
//        if (sceneName == "Scene 1")
//            resetpos = new Vector3(-8.9f, 0.2f, -4.6f);
//        else if (sceneName == "Scene 2")
//            resetpos = new Vector3(0f, 0.2f, -16.21f);
//        else
//            transform.position = transform.position;
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        if (Input.GetKey(KeyCode.UpArrow))
//        {
//            speed += 2f * Time.deltaTime;
//        }
//        else if (Input.GetKey(KeyCode.DownArrow))
//        {
//            speed -= 2f * Time.deltaTime;
//        }
//        else
//        {
//            speed -= Time.deltaTime;
//        }

//        transform.Translate(Vector3.forward * speed);
//        if (Input.GetKey(KeyCode.LeftArrow))
//        {
//            transform.Rotate(Vector3.down * turnspeed * Time.deltaTime);
//        }
//        else if (Input.GetKey(KeyCode.RightArrow))
//        {
//            transform.Rotate(Vector3.up * turnspeed * Time.deltaTime);
//        }

//        //if (Input.GetKey(KeyCode.UpArrow))
//        //{
//        //    speed += Time.deltaTime;
//        //    transform.Translate(Vector3.forward * speed * Time.deltaTime);
//        //    if (Input.GetKey(KeyCode.LeftArrow))
//        //    {
//        //        transform.Rotate(Vector3.down * turnspeed * Time.deltaTime);
//        //    }
//        //    else if (Input.GetKey(KeyCode.RightArrow))
//        //    {
//        //        transform.Rotate(Vector3.up * turnspeed * Time.deltaTime);
//        //    }
//        //}
//        //else if (Input.GetKey(KeyCode.DownArrow))
//        //{
//        //    transform.Translate(Vector3.back * speed * Time.deltaTime);
//        //    if (Input.GetKey(KeyCode.RightArrow))
//        //    {
//        //        transform.Rotate(Vector3.down * turnspeed * Time.deltaTime);
//        //    }
//        //    else if (Input.GetKey(KeyCode.LeftArrow))
//        //    {
//        //        transform.Rotate(Vector3.up * turnspeed * Time.deltaTime);
//        //    }
//        //}
//        //else if (Input.GetKey(KeyCode.Space))
//        //{
//        //    speed = speed - 2 * Time.deltaTime;
//        //}
//        //else
//        //{
//        //    speed = speed - 0.5f * Time.deltaTime;
//        //    transform.Translate(Vector3.zero);
//        //    transform.Rotate(Vector3.zero);
//        //}
//    }

//    private void OnTriggerEnter(Collider other)
//    {
//        if (other.gameObject.CompareTag("Finish"))
//        {
//            Time.timeScale = 0f;
//            manager.finish_panel.SetActive(true);
//        }
//    }

//    private void OnCollisionEnter(Collision collision)
//    {
//        if (collision.gameObject.CompareTag("crash"))
//        {
//            transform.position = resetpos;
//            transform.rotation = Quaternion.identity;
//            if (rb != null)
//            {
//                rb.linearVelocity = Vector3.zero;
//                rb.angularVelocity = Vector3.zero;
//            }
//        }
//    }
//}

using UnityEngine;
using UnityEngine.SceneManagement;

public class Box_Player : MonoBehaviour
{
    public Rigidbody rb;

    public float speed = 0f;
    public float acceleration = 8f;
    public float maxSpeed = 20f;
    public float reverseSpeed = 8f;
    public float brakeForce = 15f;
    public float deceleration = 3f;
    public float turnSpeed = 60f;

    private Game_Manager manager;
    private Vector3 resetpos;
    public AudioSource engineSound;
    public float minPitch = 0.8f;
    public float maxPitch = 2f;

    [Header("Mobile Controls")]
    private bool Accelerator_pressed;
    private bool Brake_pressed;
    private bool Right_pressed;
    private bool Left_pressed;

    private float moveInput;
    private float turnInput;

    void Start()
    {
        engineSound.Stop();

        manager = FindFirstObjectByType<Game_Manager>();

        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "Scene 1")
            resetpos = new Vector3(-8.9f, 0.2f, -4.6f);
        else if (sceneName == "Scene 2")
            resetpos = new Vector3(0f, 0.2f, -16.21f);
        else
            resetpos = transform.position;

        if (rb == null)
            rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        moveInput = 0f;
        turnInput = 0f;

        // Inputs for forward and backward
        if (Input.GetKey(KeyCode.UpArrow) || Accelerator_pressed)
            moveInput = 1f;
        else if (Input.GetKey(KeyCode.DownArrow) || Brake_pressed)
            moveInput = -1f;

        // Inputs for right and left
        if (Input.GetKey(KeyCode.LeftArrow) || Left_pressed)
            turnInput = -1f;
        else if (Input.GetKey(KeyCode.RightArrow) || Right_pressed)
            turnInput = 1f;

        // Brake with space
        if (Input.GetKey(KeyCode.Space))
        {
            speed = Mathf.MoveTowards(speed, 0f, brakeForce * Time.deltaTime);
        }

        // Accelerate forward
        if (moveInput > 0f)
        {
            speed = Mathf.MoveTowards(speed, maxSpeed, acceleration * Time.deltaTime);
        }
        // Reverse or brake
        else if (moveInput < 0f)
        {
            if (speed > 0f)
                speed = Mathf.MoveTowards(speed, 0f, brakeForce * Time.deltaTime);
            else
                speed = Mathf.MoveTowards(speed, -reverseSpeed, acceleration * Time.deltaTime);
        }
        // Gradually slow down when no key is pressed
        else
        {
            speed = Mathf.MoveTowards(speed, 0f, deceleration * Time.deltaTime);
        }

        if (Mathf.Abs(speed) > 0.1f)
        {
            if (!engineSound.isPlaying)
                engineSound.Play();
        }
        else
        {
            //if (engineSound.isPlaying)
            //    engineSound.Stop();
        }

        engineSound.pitch = Mathf.Lerp(
            minPitch,
            maxPitch,
            Mathf.Clamp01(Mathf.Abs(speed) / maxSpeed)
        );
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        // Move using Rigidbody
        Vector3 movement = transform.forward * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);

        // Steering
        if (Mathf.Abs(speed) > 0.1f)
        {
            float direction = speed >= 0f ? 1f : -1f;

            Quaternion turn = Quaternion.Euler(
                0f,
                turnInput * turnSpeed * direction * Time.fixedDeltaTime,
                0f
            );

            rb.MoveRotation(rb.rotation * turn);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Finish"))
        {
            Time.timeScale = 0f;

            if (manager != null)
                manager.finish_panel.SetActive(true);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("crash"))
        {
            transform.position = resetpos;
            transform.rotation = Quaternion.identity;
            speed = 0f;

            if (rb != null)
            {
                rb.position = resetpos;
                rb.rotation = Quaternion.identity;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
    }

    public void AcceleratorDown()
    {
        Accelerator_pressed = true;
    }

    public void AcceleratorUp()
    {
        Accelerator_pressed = false;
    }

    public void BrakeDown()
    {
        Brake_pressed = true;
    }

    public void BrakeUp()
    {
        Brake_pressed = false;
    }

    public void RightDown()
    {
        Right_pressed = true;
    }

    public void RightUp()
    {
        Right_pressed = false;
    }

    public void LeftDown()
    {
        Left_pressed = true;
    }

    public void LeftUp()
    {
        Left_pressed = false;
    }
}