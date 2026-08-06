using UnityEngine;

public class FollowCam : MonoBehaviour
{
    public Transform target;
    private Transform tr;

    public float dist = 10f;
    public float height = 5f;
    public float smoothRate = 5f;


     void Start()
    {
        tr = GetComponent<Transform>();
    }

  
    void LateUpdate()
    {
        
        float currAngle = Mathf.LerpAngle(tr.eulerAngles.y, 
                                        target.eulerAngles.y, 
                                           smoothRate * Time.deltaTime);

        Quaternion rot = Quaternion.Euler(0, currAngle, 0);
        //생성된 각도로 유니티에서 사용ㅎ는 각도(쿼터니언)으로 변환
       
        tr.position = target.position - (Vector3.forward * dist) + Vector3.up * height;
        //카메라의 위치 설정 = 타겟 위치에서 뒤로 dist 만큼 위로 height 만큼

        tr.LookAt(target);
        //타겟 쳐다보게 하기
    }
}
