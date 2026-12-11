using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(AudioLowPassFilter))]
public class IntermittentEmitter : MonoBehaviour
{
    private AudioSource _source;
    private AudioLowPassFilter _lpf;

    [SerializeField] private AudioResource[] _clips;
    private int _prevIndex = -1;

    // Amplitude
    [SerializeField] private bool _setAmp = true;
    [SerializeField, Range(0.0f, 1.0f)] private float _minAmp = 0.75f;
    [SerializeField, Range(0.0f, 1.0f)] private float _maxAmp = 1.0f;
    
    [SerializeField] private bool _setPitch = true;
    [SerializeField, Range(-3.0f, 3.0f)] private float _minPitch = 0.8f;
    [SerializeField, Range(-3.0f, 3.0f)] private float _maxPitch = 1.2f;
    
    [SerializeField] private bool _setLpfCutoff = true;
    [SerializeField, Range(20.0f, 20000.0f)] private float _minLpfCutoff = 1200.0f;
    [SerializeField, Range(20.0f, 20000.0f)] private float _maxLpfCutoff = 20000.0f;
    
    [SerializeField] private float _waitOffset = 2.0f;

    [SerializeField] private Transform _player;
    
    void Awake()
    {
        _source = GetComponent<AudioSource>();
        _lpf = GetComponent<AudioLowPassFilter>();
        
        _player = GameObject.Find("Player").transform;
    }
    
    void Start() 
    {
        _source.playOnAwake = false;
        _source.loop = false;
        _source.spatialBlend = 1.0f;
        
        SetPlaybackParameters();
    }

    void SetPlaybackParameters()
    {
        // Create variable for use anywhere in this function
        int index;

        // Run code at least once
        do
        {
            index = Random.Range(0, _clips.Length);
        } while (index == _prevIndex);
        
        // Update for next iteration
        _prevIndex = index;
        
        _source.resource = _clips[index];

        if (_setAmp)
        {
            _source.volume = Random.Range(_minAmp, _maxAmp);
        }

        if (_setPitch)
        {
            _source.pitch = Random.Range(_minPitch, _maxPitch);
        }

        if (_setLpfCutoff)
        {
            _lpf.cutoffFrequency = Random.Range(_minLpfCutoff, _maxLpfCutoff);
        }
        
        // transform.position = GenerateRelativeRandomPos(_player.position, maxRadius: _source.maxDistance);

        Vector3 direction = Random.onUnitSphere;
        direction.y = Mathf.Abs(direction.y);
        direction *= Random.Range(3.0f, _source.maxDistance);
        
        transform.position = _player.position + direction;

        StartCoroutine(PlaySound());
    }

    IEnumerator PlaySound()
    {
        _source.Play();

        yield return new WaitForSeconds(
            Random.Range(_source.clip.length, _source.clip.length + _waitOffset)
        );
        
        SetPlaybackParameters();
    }

    Vector3 GenerateRelativeRandomPos(Vector3 pos, float minRadius = 3.0f, float maxRadius = 50.0f)
    {
        float radius = Random.Range(minRadius, maxRadius);
        
        float angleHorizontal = Random.Range(0, 2 * Mathf.PI);
        float angleVertical = Random.Range(0, Mathf.PI);

        return new Vector3(
            pos.x + Mathf.Cos(angleHorizontal) * radius,
            pos.y + Mathf.Sin(angleVertical) * radius,
            pos.z + Mathf.Sin(angleHorizontal) * radius
        );
    }
}
