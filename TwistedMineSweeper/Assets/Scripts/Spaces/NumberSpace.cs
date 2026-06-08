using UnityEngine;

public class NumberSpace : Space
{
    private int _numberOfBombsNearBy;

    protected void Reveal()
    {
        base.Reveal(this);
    }

    public void SetNumberOfBombsNearBy(int numberOfBombsNearBy)
    {
        _numberOfBombsNearBy = numberOfBombsNearBy;
    }
}
