#region

using UnityEngine;

#endregion

public interface IRotator
{
    public Vector3 Direction { get; }

    public Vector3 EulerAngles { get; }

    public void RotateIn(Vector3 direction, Vector3 rotationMultipliers);
}