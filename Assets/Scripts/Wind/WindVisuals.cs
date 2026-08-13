#region

using UnityEngine;

#endregion

public class WindVisuals : MonoBehaviour
{
    [SerializeField] private Transform _visuals;
    [SerializeField] private Transform _followingObject;

    private Wind _wind;

    public void Initialize(Wind wind)
    {
        _wind = wind;
    }

    private void LateUpdate()
    {
        _visuals.position = _followingObject.position;
        _visuals.forward = _wind.Direction;
    }
}