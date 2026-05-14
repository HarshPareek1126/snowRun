using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target; // Assign your player here

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = new Vector3(target.position.x, target.position.y, transform.position.z);
        }
    }
}