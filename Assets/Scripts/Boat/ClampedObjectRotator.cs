#region

using UnityEngine;

#endregion

public class ClampedObjectRotator : IRotator
{
    private readonly ObjectRotator _objectRotator;
    private readonly float _minAngle;
    private readonly float _maxAngle;

    public Vector3 Direction => _objectRotator.Direction;
    public Vector3 EulerAngles => _objectRotator.EulerAngles;

    public ClampedObjectRotator(ObjectRotator objectRotator, float minAngle, float maxAngle)
    {
        _objectRotator = objectRotator;
        _minAngle = minAngle;
        _maxAngle = maxAngle;
    }

    public void RotateIn(Vector3 direction, Vector3 rotationMultipliers)
        //именно такая фигня - причина по которой я ненавижу работать с углами
        //можно ли было это ограничение как-то проще сделать? :(((
    {
        float rotationStep = _objectRotator.RotationStep;

        Vector3 newFullRotation = _objectRotator.EulerAngles + Vector3.Scale(direction, rotationMultipliers) * rotationStep;
        Vector3 clampedRotation = GetEulerAnglesWithinLimits(newFullRotation);

        Vector3 currentRotation = NormalizeAngle(_objectRotator.EulerAngles);

        Vector3 deltaRotation = clampedRotation - currentRotation;

        rotationMultipliers = new Vector3(
            Mathf.Clamp01(Mathf.Abs(deltaRotation.x / rotationStep)),
            Mathf.Clamp01(Mathf.Abs(deltaRotation.y / rotationStep)),
            Mathf.Clamp01(Mathf.Abs(deltaRotation.z / rotationStep)));

        _objectRotator.RotateIn(direction, rotationMultipliers);
    }

    private Vector3 GetEulerAnglesWithinLimits(Vector3 cameraEulerAngles)
    {
        cameraEulerAngles.x = ClampAngle(cameraEulerAngles.x, _minAngle, _maxAngle);
        cameraEulerAngles.y = ClampAngle(cameraEulerAngles.y, _minAngle, _maxAngle);

        return cameraEulerAngles;
    }

    private float ClampAngle(float angle, float min, float max)
    {
        angle = NormalizeAngle(angle);
        min = NormalizeAngle(min);
        max = NormalizeAngle(max);

        if (min > max)
        {
            if (angle >= min || angle <= max)
                return angle;

            float clampAngle = Mathf.Abs(min - angle) < Mathf.Abs(max - angle) ? min : max;

            return clampAngle;
        }

        return Mathf.Clamp(angle, min, max);
    }

    private Vector3 NormalizeAngle(Vector3 angle)
    {
        angle = new Vector3(NormalizeAngle(angle.x), NormalizeAngle(angle.y), NormalizeAngle(angle.z));

        return angle;
    }

    private float NormalizeAngle(float angle)
    {
        angle = (angle % 360 + 360) % 360;

        return angle;
    }
}