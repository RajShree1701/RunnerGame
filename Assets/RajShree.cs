using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using DG.Tweening;

public class RajShree : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Rigidbody RajshreeRB;
    [SerializeField] private float speed = 10.0f;
    //[SerializeField] private float degreesPerSecond = 2.0f;

    //GameObject CubeStart;
    //GameObject CubeEnd;
    //GameObject CubeMove;
    //int interpolationcount = 500;
    //int elapsedtime = 0;
    //int maxFrameReset = 900;

    //[SerializeField] private Transform target;

    void Start()
    {
        RajshreeRB = GetComponent<Rigidbody>();

        //CubeStart = GameObject.CreatePrimitive(PrimitiveType.Cube);
        //CubeStart.transform.position = new Vector3(-5, 0.5f, 0);

        //CubeEnd = GameObject.CreatePrimitive(PrimitiveType.Cube);
        //CubeEnd.transform.position = new Vector3(5, 0.5f, 0);

        //CubeMove = GameObject.CreatePrimitive(PrimitiveType.Cube);
        //CubeMove.transform.position = CubeStart.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        transform.position = transform.position + new Vector3(horizontal * speed * Time.deltaTime, 0, vertical * speed * Time.deltaTime);

        //transform.Translate(Vector3.forward*Time.deltaTime);
        //transform.Translate(Vector3.right*Time.deltaTime);

        //transform.Translate(Vector3.up * Time.deltaTime);
        //transform.Translate(Vector3.back*Time.deltaTime);

        //transform.Rotate(0, 0, degreesPerSecond* Time.deltaTime);
        //Debug.Log(Time.deltaTime);

        //    float step=speed*Time.deltaTime;

        //    transform.position = Vector3.MoveTowards(transform.position, target.position, step);

        //    if(Vector3.Distance(transform.position, target.position) < 1f )
        //    {
        //        target.position *= -1.0f;
        //    }
        //}

        //float movement = (float)elapsedtime / interpolationcount;

        //CubeMove.transform.position = Vector3.Lerp(CubeStart.transform.position, CubeEnd.transform.position, movement);

        //elapsedtime = (elapsedtime + 1) % (maxFrameReset);
        //Debug.Log(elapsedtime);

        //transform.DOMove(new Vector3(5,5,5),2f).SetEase(Ease.InOutSine).SetLoops(-1,LoopType.Yoyo);
    }
}






//elapsedtime = how many seconds have passed since you started the movement.

//interpolationCount = This is the total time you want the movement to take.

//Example:

//If interpolationCount = 2
//→ you want the movement to take 2 seconds.

//If interpolationCount = 5
//→ the movement should take 5 seconds.
