using UnityEngine;

public class CalculatorFunctionalKey : CalculatorItemView
{
    [SerializeField] private OperationType _operationType;
    public override void OnKeyPressed()
    {
        Calculator.Instance.OnEnterOperator(_operationType);
    }
}
