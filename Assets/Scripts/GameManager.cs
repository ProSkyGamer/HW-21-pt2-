#region

using UnityEngine;

#endregion

public class GameManager : MonoBehaviour
// я бы переназвал его в BoatManager, но как-то неправильно, что он тогда будет ветром управлять
{
    [SerializeField] private Boat _boat;

    [SerializeField] private float _windChangeInterval;
    [SerializeField] private WindVisuals _windVisuals;
    private Wind _wind;
    private WindController _windController;

    private BoatInputController _boatInputController;
    private BoatMoveController _boatMoveController;

    private void Awake()
    {
        _wind = new Wind();
        _windController = new WindController(_wind, _windChangeInterval);
        _windController.Enable();

        _boatInputController = new BoatInputController(_boat);
        _boatInputController.Enable();

        _boatMoveController = new BoatMoveController(_wind, _boat);
        _boatMoveController.Enable();

        _windVisuals.Initialize(_wind);
    }

    private void Update()
    {
        _boatInputController.ProcessUpdate(Time.deltaTime);
        _boatMoveController.ProcessUpdate(Time.deltaTime);
        _windController.ProcessUpdate(Time.deltaTime);
    }
}