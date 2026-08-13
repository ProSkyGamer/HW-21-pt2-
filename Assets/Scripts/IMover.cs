#region

using UnityEngine;

#endregion

public interface IMover
{
    public float Speed { get; }

    public void Move(Vector3 direction, float speedCoeff);
}