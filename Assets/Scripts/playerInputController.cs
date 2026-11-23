//using System.Numerics;
//using System.Numerics;
//using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControler : MonoBehaviour
{
    public Vector2 move,mousePos;
    bool jump, isGrounded, _isAttack;
    Rigidbody rb;
    public Vector3 _lookAtPos;
    float directionX, directionZ;
    [SerializeField] float speed = 1f;
    [SerializeField] float ThrustForce = 10000f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    RaycastHit _hitMouse; // Guarda la información del punto donde choca el rayo del ratón
    [SerializeField] LayerMask _clickableLayers; // Permite elegir en el Inspector qué capas puede detectar el ratón
    [SerializeField] private GameObject  _rocketPrefab; 
    [SerializeField] Transform _fireStartPos;
    void Start()
    {
        //rb = GetComponentInChildren<Rigidbody>();
        rb = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        if (jump)
        {
        Jump();
        }
        if (_isAttack)
        {
            Fire(); // True o false si el botón está pulsado o no.
        }
        LookAtMouse();
    }
    private void Move(){

        //directionX = move.x;
        //directionZ = move.y;

        //transform.Translate(directionX * speed * Time.deltaTime, 0, directionZ * Time.deltaTime * speed);
        
        Vector3 dir = transform.right * move.x + transform.forward * move.y;
        Vector3 v = rb.linearVelocity;
        rb.linearVelocity = new Vector3(dir.x * speed, v.y, dir.z * speed);
    }
        
    
    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    private void Jump()
    {
        Debug.Log("Jumping!");//Para ver en la consola si está corriendo en Unity
        //if (!isGrounded) return;
        //rb.AddRelativeForce(Vector3.up * ThrustForce * Time.fixedDeltaTime);
        Vector3 v = rb.linearVelocity;
        v.y = 0;
        rb.linearVelocity = v;
        rb.AddForce(Vector3.up * ThrustForce * Time.fixedDeltaTime);
        //rb.GetAccumulatedForce(Vector3.down,)
        jump = false;
    }
   
   
   
   public void OnJump(InputValue value)
    {
        jump = value.isPressed;
    }

    /*private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Ground Trigger!");
        isGrounded = true;
    }
    private void OnTriggerExit(Collider other)
    {
        isGrounded = false;
    }*/
    public void OnAttack(InputValue value)
    {
        _isAttack = value.isPressed; // True o false si el botón está pulsado o no.
    }
    public void OnMouseMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        mousePos = input; // Guardamos la posición del mouse en coordenadas de pantalla en un Vector 2D
        UpdateMousePosInWorld(); // Hay que convertir las coordenadas de pantalla (en 2D, X e Y), a coordenadas 3D (X, Y, Z) del mundo.
    }
    private void UpdateMousePosInWorld()
    {
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        Physics.Raycast(ray, out _hitMouse, 1000, _clickableLayers);
        _lookAtPos = new Vector3(_hitMouse.point.x, this.transform.position.y, _hitMouse.point.z);
    }

    private void Fire()
    {
        RocketMover newProjectile = Instantiate(_rocketPrefab, _fireStartPos.position, this.transform.rotation).GetComponent<RocketMover>();
        newProjectile.transform.LookAt(_lookAtPos);
    }

    private void LookAtMouse()
    {
        Vector3 dir = _lookAtPos - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude < 0.01f) return; // evita girar de forma rara si el ratón está encima del jugador
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 5f * Time.deltaTime);
    }

}

