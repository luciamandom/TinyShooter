using UnityEngine;

public class RocketMover : MonoBehaviour
{
    private Rigidbody _rigidbody;
    public float _speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
    void Start()
    {
        _rigidbody.linearVelocity = transform.forward * _speed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) Destroy(this.gameObject);
    }
}
