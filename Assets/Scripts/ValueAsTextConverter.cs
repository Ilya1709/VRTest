using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ValueAsTextConverter : MonoBehaviour
{
    public StringEvent OnValueConverted;
    public void Convert(object value)
    {
        OnValueConverted?.Invoke(value.ToString());
    }

    public void Convert(int value)
    {
        OnValueConverted?.Invoke(value.ToString());
    }

    public void Convert(float value)
    {
        OnValueConverted?.Invoke(value.ToString());
    }

    public void Convert(bool value)
    {
        OnValueConverted?.Invoke(value.ToString());
    }
}
