using UnityEngine;

public class BallCtrl : MonoBehaviour
{
    Rigidbody rb;
    public float speed = 5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");

        
        Vector3 dir = new Vector3(h, 0, v);

        //print("일반 벡터 - " + dir.magnitude);
        //print("정규화 벡터 - " + dir.normalized.magnitude);

        rb.AddForce(dir.normalized * speed);
    }

    private void OnCollisionEnter(Collision collision)
    {
        //isTrigger 미체크
        print("충돌 발생");
        if (collision.gameObject.CompareTag("Box"))
        {
            Destroy(collision.gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //istrigger 체크
        print("관통 발생");
        if (other.gameObject.CompareTag("Box"))
        {
            //물리적 삭제
            Destroy(other.gameObject);

            //소프트웨어저 삭제
            //other.gameObject.SetActive(false);

        }
    }
}
