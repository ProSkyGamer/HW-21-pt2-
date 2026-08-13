#region

using UnityEngine;

#endregion

public class ObjectRotator : IRotator
{
    private readonly Transform _transform;
    private readonly float _rotationPerSecond;

    public Vector3 Direction => _transform.forward;
    public Vector3 EulerAngles => _transform.localEulerAngles;

    public float RotationStep => _rotationPerSecond * Time.deltaTime;

    public ObjectRotator(Transform transform, float rotationPerSecond)
    {
        _transform = transform;
        _rotationPerSecond = rotationPerSecond;
    }

    public void RotateIn(Vector3 direction, Vector3 rotationMultipliers)
    {
        Vector3 eulerAngles = EulerAngles + Vector3.Scale(direction, rotationMultipliers) * RotationStep;

        Quaternion newRotation = Quaternion.Euler(eulerAngles);

        _transform.localRotation = newRotation;
    }
}