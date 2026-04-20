using UnityEngine;

public class CameraHandler : MonoBehaviour
{
    [SerializeField] private Transform _targetTransform;

    Vector3 _camOffset;
    void Start()
    {
        _camOffset = transform.position - _targetTransform.position;
    }

    void LateUpdate()
    {
        transform.position = _targetTransform.position + _camOffset;
    }
}
