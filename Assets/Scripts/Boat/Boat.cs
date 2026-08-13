#region

using UnityEngine;

#endregion

public class Boat : MonoBehaviour
{
    [SerializeField] private Transform _sailTransform;
    [SerializeField] private float _sailRotationPerSecond;
    [SerializeField] private float _rotationPerSecond;
    [SerializeField] private float _speed;

    private IRotator _boatRotator;
    private ClampedObjectRotator _sailRotator;

    private IMover _boatMover;

    public Vector3 SailDirection => _sailRotator.Direction;
    public Vector3 Direction => _boatRotator.Direction;

    private void Awake()
    {
        _boatRotator = new ObjectRotator(transform, _rotationPerSecond);
        _sailRotator = new ClampedObjectRotator(new ObjectRotator(_sailTransform, _sailRotationPerSecond), -90f, 90f);
        _boatMover = new ObjectMover(transform, _speed);
    }

    public void RotateIn(Vector3 direction)
    {
        _boatRotator.RotateIn(direction, Vector3.one);
    }

    public void RotateSailIn(Vector3 direction)
    {
        _sailRotator.RotateIn(direction, Vector3.one);
    }

    public void MoveIn(Vector3 direction, float speedCoeff)
    {
        _boatMover.Move(direction, speedCoeff);
    }
}