#region

using UnityEngine;

#endregion

public class BoatInputController : Controller
{
    private readonly Boat _boat;

    private readonly KeyCode _sailRightRotationKey = KeyCode.Q;
    private readonly KeyCode _sailLeftRotationKey = KeyCode.E;
    private readonly KeyCode _boatRightRotationKey = KeyCode.A;
    private readonly KeyCode _boatLeftRotationKey = KeyCode.D;

    public BoatInputController(Boat boat)
    {
        _boat = boat;
    }

    protected override void ProcessUpdateInternal(float deltaTime)
    {
        if (Input.GetKey(_sailRightRotationKey))
            _boat.RotateSailIn(new Vector3(0f, 1f, 0f));
        else if (Input.GetKey(_sailLeftRotationKey))
            _boat.RotateSailIn(new Vector3(0f, -1f, 0f));

        if (Input.GetKey(_boatRightRotationKey))
            _boat.RotateIn(new Vector3(0f, 1f, 0f));
        else if (Input.GetKey(_boatLeftRotationKey))
            _boat.RotateIn(new Vector3(0f, -1f, 0f));
    }
}