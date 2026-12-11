using UnityEngine;

public class TargetBehavior : MonoBehaviour
{
    
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.tag == "Bullet")
        {
            SceneController._Score++;
            Destroy(gameObject);
        }
    }
}
