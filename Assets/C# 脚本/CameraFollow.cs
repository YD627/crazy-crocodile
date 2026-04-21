using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    void LateUpdate()
    {
        if (target != null)
        {
            // 只更新摄像机的 X 轴位置
            transform.position = new Vector3(target.position.x, transform.position.y, transform.position.z);
        }
    }
}