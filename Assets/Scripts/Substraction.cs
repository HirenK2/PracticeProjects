using UnityEngine;

public class Substraction : MonoBehaviour, IArithmeticOperation
{
    public OperationType GetOperationType()
    {
        return OperationType.SUBSTRACTION;
    }

    public double GetOutput(double value1, double value2)
    {
        return value1 - value2;
    }
}
