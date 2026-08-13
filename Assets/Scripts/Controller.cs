public abstract class Controller
{
    private bool _isEnabled;

    public void Enable()
    {
        _isEnabled = true;
    }

    public void Disable()
    {
        _isEnabled = false;
    }

    public void ProcessUpdate(float deltaTime)
    {
        if (_isEnabled == false)
            return;

        ProcessUpdateInternal(deltaTime);
    }

    protected abstract void ProcessUpdateInternal(float deltaTime);
}