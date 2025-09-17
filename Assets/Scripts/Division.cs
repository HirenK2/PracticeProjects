using UnityEngine;

public class Division : MonoBehaviour, IArithmeticOperation
{
    public OperationType GetOperationType()
    {
        return OperationType.DIVISION;
    }

    public double GetOutput(double value1, double value2)
    {
        return value1 / value2;
    }
}
