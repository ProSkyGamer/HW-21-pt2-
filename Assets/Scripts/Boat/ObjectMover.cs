#region

using UnityEngine;

#endregion

public class ObjectMover : IMover
{
    private readonly Transform _transform;

    public float Speed { get; }

    public ObjectMover(Transform transform, float speed)
    {
        _transform = transform;
        Speed = speed;
    }

    public void Move(Vector3 direction, float speedCoeff)
    {
        Vector3 moveVector = direction * (speedCoeff * Speed * Time.deltaTime);

        _transform.position += moveVector;
    }
}