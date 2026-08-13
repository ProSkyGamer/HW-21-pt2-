#region

using UnityEngine;

#endregion

public class BoatMoveController : Controller
{
    private readonly Boat _boat;
    private readonly Wind _wind;

    public BoatMoveController(Wind wind, Boat boat)
    {
        _wind = wind;
        _boat = boat;
    }

    protected override void ProcessUpdateInternal(float deltaTime)
    {
        float windForce = Vector3.Dot(_wind.Direction.normalized, _boat.SailDirection.normalized);
        windForce = Mathf.Max(0, windForce);

        float boatForce = Vector3.Dot(_boat.Direction.normalized, _boat.SailDirection.normalized);
        boatForce = Mathf.Max(0, boatForce);

        float speedCoeff = windForce * boatForce;

        _boat.MoveIn(_boat.Direction, speedCoeff);
    }
}