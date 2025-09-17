using System;
using UnityEngine;

public partial class Calculator
{
    [Serializable]
    internal struct ArithmeticOperationDataBinder
    {
        [SerializeField] private OperationType _operationType;
        [Tooltip("Drag And Drop Related Operation Interface Objects")] [SerializeField] private MonoBehaviour _operation;
        [SerializeField] private int _orderOfExecution;
        [SerializeField] private char _operatorSymbol;

        public OperationType OperationType { get => _operationType; }
        public MonoBehaviour Operation { get => _operation; }
        public int OrderOfExecution { get => _orderOfExecution; }
        public char OperatorSymbol { get => _operatorSymbol; }
        public IArithmeticOperation Operator { get => _operation as IArithmeticOperation; }
    }
}
