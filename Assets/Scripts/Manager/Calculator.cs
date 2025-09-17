using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class Calculator : MonoBehaviour
{
    public static Calculator Instance { get; private set; }

    [SerializeField] private ArithmeticOperationDataBinder[] _operationDataBinders;

    private Dictionary<OperationType, ArithmeticOperationDataBinder> _operatorBinderDict = new Dictionary<OperationType, ArithmeticOperationDataBinder>();
    private int _maxOrderIndexOfOperator;

    private List<double> _numbersToOperate = new List<double>();
    private List<OperationType> _operators = new List<OperationType>();

    private bool _isNewNumber = true;
    private const double _defaultNumericValue = Mathf.Infinity;
    private double _currentNumber = _defaultNumericValue;

    private bool _isFractionalNumber = false;
    private const double _defaultFractionDividerValue = 1;
    private double _currentFractionDivider = _defaultFractionDividerValue;

    public static Action<string> OnExpressionChange;
    public static Action<char> OnInputReceived;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        Init();
    }

    private void Init()
    {
        for (int i = 0; i < _operationDataBinders.Length; i++)
        {
            if (!_operatorBinderDict.ContainsKey(_operationDataBinders[i].OperationType))
            {
                _operatorBinderDict.Add(_operationDataBinders[i].OperationType, _operationDataBinders[i]);
            }
        }
        _maxOrderIndexOfOperator = _operatorBinderDict.Values.Max(x => x.OrderOfExecution);
    }

    public void OnEnterOperator(OperationType operationType)
    {
        switch (operationType)
        {
            case OperationType.EQUALS:
                AddNumberToStack(_currentNumber);
                CalculateResult();
                break;

            case OperationType.CLEAR_SCREEN:
                ClearExpression();
                break;

            case OperationType.CLEAR_LAST_ENTRY:
                ClearLastEntry();
                break;

            case OperationType.DECIMAL_POINT:
                _isFractionalNumber = true;
                OnInputReceived?.Invoke('.');
                break;

            default:
                AddNumberToStack(_currentNumber);
                AddOperatorToStack(operationType);
                ResetNumericValidators();
                break;
        }

        ///NOTES : Also can make a binder for non-arithmetic operators (=,AC,.) and use as we used for arithmetic op (op.Perform()) and avoid switch-case, but due to time constraints i'm skipping that part in the submission.
    }

    public void OnEnterNumeric(int num)
    {
        if (_isNewNumber)
        {
            _isNewNumber = false;
            if (_isFractionalNumber)
            {
                _currentNumber = GetFractionalNumber(num);
            }
            else
            {
                _currentNumber = num;
            }
        }
        else
        {
            if (_isFractionalNumber)
            {
                _currentNumber = _currentNumber + GetFractionalNumber(num);
            }
            else
            {
                _currentNumber = (_currentNumber * 10) + num;
            }
        }
        OnInputReceived?.Invoke((char)('0' + num));
    }

    private double GetFractionalNumber(int num)
    {
        _currentFractionDivider *= 10;
        return num / _currentFractionDivider;
    }

    private void AddNumberToStack(double value)
    {
        _numbersToOperate.Add(value);
    }

    private void AddOperatorToStack(OperationType operationType)
    {
        _operators.Add(operationType);
        OnInputReceived?.Invoke(_operatorBinderDict[operationType].OperatorSymbol);
    }

    public void CalculateResult()
    {
        for (int i = 0; i <= _maxOrderIndexOfOperator; i++)
        {
            for (int j = 0; j < _operators.Count;)
            {
                if (_operatorBinderDict[_operators[j]].OrderOfExecution == i)
                {
                    _numbersToOperate[j] = GetOutputOfOperation(_numbersToOperate[j], _numbersToOperate[j + 1], _operators[j]);
                    _operators.RemoveAt(j);
                    _numbersToOperate.RemoveAt(j + 1);
                }
                else
                {
                    j++;
                }
            }
        }
        _currentNumber = _numbersToOperate[0];
        ResetEquation();
        OnExpressionChange?.Invoke(_currentNumber.ToString());
    }

    private double GetOutputOfOperation(double value1, double value2, OperationType operationType)
    {
        return _operatorBinderDict[operationType].Operator.GetOutput(value1, value2);
    }

    private void ResetEquation()
    {
        ResetStack();
    }

    private void ResetNumericValidators()
    {
        _isNewNumber = true;
        _currentNumber = _defaultNumericValue;
        _isFractionalNumber = false;
        _currentFractionDivider = _defaultFractionDividerValue;
    }

    private void ResetStack()
    {
        _operators.Clear();
        _numbersToOperate.Clear();
    }

    private void ClearExpression()
    {
        ResetNumericValidators();
        ResetStack();
        OnExpressionChange?.Invoke(string.Empty);
    }

    private void ClearLastEntry()
    {
        ///Remaining Due To Time Constraints
    }
}
