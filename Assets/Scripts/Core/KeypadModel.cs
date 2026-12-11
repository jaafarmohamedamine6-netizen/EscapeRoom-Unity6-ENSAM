using System.Collections.Generic;

namespace EscapeRoom
{
    public enum KeypadAttemptStatus
    {
        InProgress,
        Success,
        WrongCode,
        AlreadySolved
    }

    public class KeypadModel
    {
        private readonly List<int> _secretCode;
        private readonly List<int> _enteredDigits = new List<int>();

        public bool IsSolved { get; private set; }
        public IReadOnlyList<int> EnteredDigits => _enteredDigits;
        public int CodeLength => _secretCode.Count;

        public KeypadModel(IEnumerable<int> secretCode)
        {
            _secretCode = new List<int>(secretCode);
        }

        public KeypadAttemptStatus EnterDigit(int digit)
        {
            if (IsSolved)
            {
                return KeypadAttemptStatus.AlreadySolved;
            }

            if (digit < 0 || digit > 9)
            {
                return KeypadAttemptStatus.InProgress;
            }

            _enteredDigits.Add(digit);

            if (_enteredDigits.Count < _secretCode.Count)
            {
                return KeypadAttemptStatus.InProgress;
            }

            bool isMatch = true;
            for (int i = 0; i < _secretCode.Count; i++)
            {
                if (_enteredDigits[i] != _secretCode[i])
                {
                    isMatch = false;
                    break;
                }
            }

            if (isMatch)
            {
                IsSolved = true;
                return KeypadAttemptStatus.Success;
            }

            _enteredDigits.Clear();
            return KeypadAttemptStatus.WrongCode;
        }

        public void ResetInput()
        {
            if (!IsSolved)
            {
                _enteredDigits.Clear();
            }
        }
    }
}
