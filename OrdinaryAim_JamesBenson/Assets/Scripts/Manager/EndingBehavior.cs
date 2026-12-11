using UnityEngine;

public class EndingBehavior : MonoBehaviour
{
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.tag == "Bullet")
        {
            SceneController.Instance.State = Utilities.GameState.Win;
            Destroy(gameObject);
        }
    }
}
