using UnityEngine;

public class CalculatorNumericKey : CalculatorItemView
{
    [SerializeField] private int _numValue;

    public override void OnKeyPressed()
    {
        Calculator.Instance.OnEnterNumeric(_numValue);
    }
}
