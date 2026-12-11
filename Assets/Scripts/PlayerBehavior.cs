using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehavior : MonoBehaviour
{
    public float MoveSpeed = 10f;
    public float RotateSpeed = 75f;
    private float _vInput;
    private float _hInput;
    public float JumpVelocity = 5f;
    private bool _isJumping;
    private Rigidbody _rb;
    public float DistanceToGround = 0.1f;
    public LayerMask GroundLayer;
    private CapsuleCollider _col;

    private GameBehavior _gameManager;

    public GameObject Bullet;
    public float BulletSpeed = 100f;
    public Vector3 BulletOffset = new Vector3(1f, 0f, 0f);
    private bool _isShooting;
    public Transform FirePoint;

    void Start()
    {
        _col = GetComponent<CapsuleCollider>();
        _rb = GetComponent<Rigidbody>();
        _gameManager = GameObject.Find("GameManager").GetComponent<GameBehavior>();
    }

    void OnMove(InputValue value)
    {
        Vector2 move = value.Get<Vector2>();
        _vInput = move.y * MoveSpeed;
        _hInput = move.x * RotateSpeed;
        //Debug.LogFormat("x {0} y: {1}", _vInput, _hInput);
    }

    void Update()
    {
        _isJumping |= Keyboard.current.spaceKey.wasPressedThisFrame;
        _isShooting |= Mouse.current.leftButton.wasPressedThisFrame;
        /*this.transform.Translate(Vector3.forward * _vInput * Time.deltaTime);
        this.transform.Rotate(Vector3.up * _hInput * Time.deltaTime);*/
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Enemy")
        {
            _gameManager.HP -= 1;
            Debug.Log("owie");
        }
        if (collision.gameObject.name == "Enemy with gun")
        {
            _gameManager.HP -= 1;
            Debug.Log("owie");
        }
        if (collision.gameObject.name == "Bullet2(Clone)")
        {
            _gameManager.HP -= 1;
            Debug.Log("ouch");
        }
        if (collision.gameObject.name == "Enemy chaser")
        {
            _gameManager.HP -= 2;
            Debug.Log("ouch");
        }
    }

    void FixedUpdate()
    {
        //move
        Vector3 rotation = Vector3.up * _hInput;
        Quaternion angleRot = Quaternion.Euler(rotation * Time.fixedDeltaTime);
        _rb.MovePosition(this.transform.position +
            this.transform.forward * _vInput * Time.fixedDeltaTime);
        _rb.MoveRotation(_rb.rotation * angleRot);

        //jump
        if (IsGrounded() && _isJumping) 
            _rb.AddForce(Vector3.up * JumpVelocity, ForceMode.Impulse);
        _isJumping = false;

        if (_isShooting) {
            Debug.Log("shooting");

            //GameObject newBullet = Instantiate(Bullet,
            //this.transform.position +  BulletOffset,
            //this.transform.rotation);
            GameObject newBullet = Instantiate(Bullet, FirePoint.position, FirePoint.rotation);
            Rigidbody BulletRB = newBullet.GetComponent<Rigidbody>();
            BulletRB.linearVelocity = this.transform.forward * BulletSpeed;
            _isShooting = false;
        }
    }
    private bool IsGrounded()
    {
        Vector3 capsuleBottom = new Vector3(_col.bounds.center.x, _col.bounds.min.y, _col.bounds.center.z);
        return Physics.CheckCapsule(_col.bounds.center, capsuleBottom, DistanceToGround, GroundLayer, QueryTriggerInteraction.Ignore);
    }
}
