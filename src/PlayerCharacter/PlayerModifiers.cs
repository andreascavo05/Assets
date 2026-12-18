using System;
using UnityEngine;

public class PlayerModifiers : MonoBehaviour
{
    public event Action OnModifiersChanged;

    public int DecayBonus { get; private set; }

    public void AddDecayBonus(int delta)
    {
        DecayBonus += delta;
        OnModifiersChanged?.Invoke();
    }

    public void ResetModifiers()
    {
        DecayBonus = 0;
        OnModifiersChanged?.Invoke();
    }
}