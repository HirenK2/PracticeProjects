using UnityEngine;
using UnityEngine.UI;

public class CalculatorView : MonoBehaviour
{
    [SerializeField] private Text _displayText;
    [SerializeField] private int _maxLineToDislpay = 3;
    private int _newLineCount = 0;

    private void OnEnable()
    {
        Calculator.OnExpressionChange += OnDisplayValueChange;
        Calculator.OnInputReceived += AddCharToDisplay;
    }

    private void OnDisable()
    {
        Calculator.OnExpressionChange -= OnDisplayValueChange;
        Calculator.OnInputReceived -= AddCharToDisplay;
    }

    private void OnDisplayValueChange(string displayVal)
    {
        if(string.IsNullOrEmpty(displayVal) || _newLineCount >= _maxLineToDislpay)
        {
            _displayText.text = displayVal;
            _newLineCount = 0;
        }
        else
        {
            _displayText.text += "\n" + displayVal;
            _newLineCount++;
        }
    }

    public void AddCharToDisplay(char c)
    {
        _displayText.text += c;
    }
}