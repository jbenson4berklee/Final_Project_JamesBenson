using UnityEngine;

public class PowerUpBehavior : MonoBehaviour
{
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.tag == "Player")
        {
            collision.gameObject.GetComponent<FPSInput>().TogglePowerUp();
            Destroy(gameObject);
        }
    }
}
