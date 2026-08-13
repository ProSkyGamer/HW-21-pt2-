#region

using UnityEngine;

#endregion

public class Wind
{
    public Vector3 Direction { get; private set; }

    public void ChooseRandomDirection()
    {
        Direction = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
    }
}