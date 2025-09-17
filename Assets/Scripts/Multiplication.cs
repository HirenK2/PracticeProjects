using UnityEngine;

public class Multiplication : MonoBehaviour, IArithmeticOperation
{
    public OperationType GetOperationType()
    {
        return OperationType.MULTIPLICATION;
    }

    public double GetOutput(double value1, double value2)
    {
        return value1 * value2;
    }
}
