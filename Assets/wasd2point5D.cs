using UnityEngine;

public class wasd2point5D : MonoBehaviour
{

    public static wasd2point5D _instance;
    Rigidbody myRB;
    public float speed = 50f;

    public bool jumped = false;
    public bool grounded = false;
    public float jumpForce = 50f;
    public KeyCode jumpKey;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Awake()
    {
         if (wasd3D._instance == null)
        {
            _instance = this;
        }
        else { Destroy(this); }
    }
    
    void Start()
    {
        myRB = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(Direction());
        //Debug.Log(lookDir());

        if (Input.GetKeyUp(jumpKey) && grounded)
        {
            jumped = true;
        }
    }

    void FixedUpdate()
    {
        Vector3 force = Direction();
        Debug.DrawRay(transform.position, force * 2f, Color.white);
        myRB.AddForce(force * speed * Time.fixedDeltaTime);

        if(jumped)
        {
            Debug.Log("Jumping");
            Jump(Time.fixedDeltaTime);
            jumped = false;
        }
    }

    Vector3 Direction()
    {
        Vector3 dir = Vector3.zero;
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        dir = new Vector3(x, 0, z);
        return dir;
    }

    void Jump(float deltaTime)
    {
        Debug.Log("Jumped");
        myRB.AddForce(Vector3.up * jumpForce * deltaTime, ForceMode.Impulse);
    }

    void OnCollisionStay(Collision collision)
    {
        grounded = true;
    }

    void OnCollisionExit(Collision collision)
    {
        grounded = false;
    }


}

