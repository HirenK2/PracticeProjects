using UnityEngine;

public interface IArithmeticOperation
{
    public OperationType GetOperationType();

    public double GetOutput(double value1, double value2);
}