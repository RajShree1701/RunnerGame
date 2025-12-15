using UnityEngine;
 
namespace RunnerGame
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float speed;
        [SerializeField] private Rigidbody rb;

        void Start()
        {
            rb=GetComponent<Rigidbody>();
        }
        void Update()
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            transform.position = transform.position + new Vector3 (vertical * speed * Time.deltaTime, 0 , horizontal * speed * Time.deltaTime);
            Debug.Log(Time.deltaTime);
        }
    }
}

