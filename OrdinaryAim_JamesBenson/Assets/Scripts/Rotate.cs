using UnityEngine;

public class Rotate : MonoBehaviour
{
    [SerializeField] private float _speed = 100.0f;
    [SerializeField] private float _waveSpeed = 20.0f;
    
    void Update()
    {
        transform.Rotate(_speed * Time.deltaTime, 0.0f, 0.0f);
    }
}
