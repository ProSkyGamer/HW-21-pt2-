public class WindController : Controller
{
    private readonly Wind _wind;

    private readonly float _windChangeInterval;
    private float _tillNextWindChange;

    public WindController(Wind wind, float windChangeInterval)
    {
        _wind = wind;
        _windChangeInterval = windChangeInterval;
    }

    protected override void ProcessUpdateInternal(float deltaTime)
    {
        _tillNextWindChange -= deltaTime;

        if (_tillNextWindChange <= 0)
        {
            _tillNextWindChange = _windChangeInterval;
            _wind.ChooseRandomDirection();
        }
    }
}