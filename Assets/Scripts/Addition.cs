using UnityEngine;

public class Addition : MonoBehaviour, IArithmeticOperation
{
    public OperationType GetOperationType()
    {
        return OperationType.ADDITION;
    }

    public double GetOutput(double value1, double value2)
    {
        return value1 + value2;
    }
}
