// PORTED_CLASS: Assets.Core.Any.JsonChecker.JsonChecker
using System;
using System.Collections.Generic;

namespace Assets.Core.Any.JsonChecker
{
    public class JsonChecker
    {
        private enum Mode
        {
            Array = 0,
            Done = 1,
            Key = 2,
            Object = 3,
        }

        private int _state;
        private long _offset;
        private readonly int _maxDepth;
        private readonly Stack<Mode> _stackMode;
        private readonly Stack<List<string>> _stackKey;
        private string _currentKey;
        private char _currentChar;
        private const int _cSpace = 0;
        private const int _cWhite = 1;
        private const int _cLcurb = 2;
        private const int _cRcurb = 3;
        private const int _cLsqrb = 4;
        private const int _cRsqrb = 5;
        private const int _cColon = 6;
        private const int _cComma = 7;
        private const int _cQuote = 8;
        private const int _cBacks = 9;
        private const int _cSlash = 10;
        private const int _cPlus = 11;
        private const int _cMinus = 12;
        private const int _cPoint = 13;
        private const int _cZero = 14;
        private const int _cDigit = 15;
        private const int _cLowA = 16;
        private const int _cLowB = 17;
        private const int _cLowC = 18;
        private const int _cLowD = 19;
        private const int _cLowE = 20;
        private const int _cLowF = 21;
        private const int _cLowL = 22;
        private const int _cLowN = 23;
        private const int _cLowR = 24;
        private const int _cLowS = 25;
        private const int _cLowT = 26;
        private const int _cLowU = 27;
        private const int _cAbcdf = 28;
        private const int _cE = 29;
        private const int _cEtc = 30;
        private const int _nrClasses = 31;
        private const int _start = 0;
        private const int _completedAnyElement = 1;
        private const int _object = 2;
        private const int _key = 3;
        private const int _colon = 4;
        private const int _value = 5;
        private const int _array = 6;
        private const int _string = 7;
        private const int _escape = 8;
        private const int _unicode1 = 9;
        private const int _unicode2 = 10;
        private const int _unicode3 = 11;
        private const int _unicode4 = 12;
        private const int _minus = 13;
        private const int _zero = 14;
        private const int _integer = 15;
        private const int _fraction = 16;
        private const int _exponent1 = 17;
        private const int _exponent2 = 18;
        private const int _exponent3 = 19;
        private const int _tr = 20;
        private const int _tru = 21;
        private const int _true = 22;
        private const int _fa = 23;
        private const int _fal = 24;
        private const int _fals = 25;
        private const int _false = 26;
        private const int _nu = 27;
        private const int _nul = 28;
        private const int _null = 29;
        private const int _keyInObject = 30;
        private const int _dotInNumber = 31;
        private const int _nrStates = 32;
        private const int _errorCodesBoundary = -1000;
        private const int _unescapedControlChar = -1001;
        private const int _wrongRootElement = -1002;
        private const int _missingColonAfterKey = -1003;
        private const int _wrongStartValue = -1004;
        private const int _wrongStartArrayElement = -1005;
        private const int _wrongUnicode = -1006;
        private const int _unexpectedMinus = -1007;
        private const int _wrongTrueLiteral = -1008;
        private const int _wrongFalseLiteral = -1009;
        private const int _wrongNullLiteral = -10010;
        private const int _dotWithoutNumber = -1011;
        private const int _unexpectedEndNumber = -1012;
        private const int _expectedCommaOrEndStruct = -1013;
        private const int _missingKey = -1014;
        private const int _expectedKeyOrEndDict = -1015;
        private const int _unexpectedEndJson = -1016;
        private const int _jsonIsTooDepth = -1017;
        private const int _identicalKeys = -1018;
        private const int _unexpectedComma = -1019;
        private const int _negativeCharCode = -1020;
        private const int _unknownError = -1021;
        private const int _unexpectedDictionaryEnd = -1022;
        private const int _unexpectedArrayEnd = -1023;
        private readonly Dictionary<int, string> _decodingErrorCodes = new Dictionary<int, string>
        {
            [_unescapedControlChar] = "unescaped control char.",
            [_wrongRootElement] = "root element must be array or dictionary.",
            [_missingColonAfterKey] = "expected ':' after key in dictionary.",
            [_wrongStartValue] = "value in dictionary or array cannot start with this char.",
            [_wrongStartArrayElement] = "none of array elements can start with this character.",
            [_wrongUnicode] = "invalid char for the '\\u' format.",
            [_unexpectedMinus] = "the minus sign can only be in front of the number and after exponent.",
            [_wrongTrueLiteral] = "the literal 'true' was expected.",
            [_wrongFalseLiteral] = "the literal 'false' was expected.",
            [_wrongNullLiteral] = "the literal 'null' was expected.",
            [_dotWithoutNumber] = "after dot in the number, there must be at least 1 digit.",
            [_unexpectedEndNumber] = "unexpected end of number.",
            [_expectedCommaOrEndStruct] = "after json element in array/dictionary expected comma or end array/dictionary.",
            [_missingKey] = "the dictionary key was expected at this point.",
            [_expectedKeyOrEndDict] = "at this position in dictionary, new key or end of dictionary was expected.",
            [_unexpectedEndJson] = "unexpected end of json.",
            [_jsonIsTooDepth] = "json nesting more than maximum allowed value.",
            [_identicalKeys] = "two identical keys found in dictionary.",
            [_unexpectedComma] = "unexpected comma.",
            [_negativeCharCode] = "char code can't be negative.",
            [_unknownError] = "unknown error.",
            [_unexpectedDictionaryEnd] = "unexpected dictionary end.",
            [_unexpectedArrayEnd] = "unexpected array end.",
        };

        private readonly int[] _asciiClass = new int[]
        {
            -1001, -1001, -1001, -1001, -1001, -1001, -1001, -1001, -1001, 1, 1, -1001, -1001, 1, -1001, -1001,
            -1001, -1001, -1001, -1001, -1001, -1001, -1001, -1001, -1001, -1001, -1001, -1001, -1001, -1001, -1001, -1001,
            0, 30, 8, 30, 30, 30, 30, 30, 30, 30, 30, 11, 7, 12, 13, 10,
            14, 15, 15, 15, 15, 15, 15, 15, 15, 15, 6, 30, 30, 30, 30, 30,
            30, 28, 28, 28, 28, 29, 28, 30, 30, 30, 30, 30, 30, 30, 30, 30,
            30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 4, 9, 5, 30, 30,
            30, 16, 17, 18, 19, 20, 21, 30, 30, 30, 30, 30, 22, 30, 23, 30,
            30, 30, 24, 25, 26, 27, 30, 30, 30, 30, 30, 2, 30, 3, 30, 30,
        };

        private readonly int[,] _stateTransitionTable = new int[,]
        {
            { 0, 0, -6, -1002, -5, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002, -1002 },
            { 1, 1, -1013, -8, -1013, -7, -1013, -3, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013, -1013 },
            { 2, 2, -1015, -9, -1015, -1015, -1015, -1015, 30, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015, -1015 },
            { 3, 3, -1014, -1014, -1014, -1014, -1014, -1014, 30, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014, -1014 },
            { 4, 4, -1003, -1003, -1003, -1003, -2, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003, -1003 },
            { 5, 5, -6, -1004, -5, -1004, -1004, -1004, 7, -1004, -1004, -1004, 13, -1004, 14, 15, -1004, -1004, -1004, -1004, -1004, 23, -1004, 27, -1004, -1004, 20, -1004, -1004, -1004, -1004 },
            { 6, 6, -6, -1005, -5, -7, -1005, -1005, 7, -1005, -1005, -1005, 13, -1005, 14, 15, -1005, -1005, -1005, -1005, -1005, 23, -1005, 27, -1005, -1005, 20, -1005, -1005, -1005, -1005 },
            { 7, -1001, 7, 7, 7, 7, 7, 7, -4, 8, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7 },
            { 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 9, 7, 7, 7 },
            { -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, 10, 10, 10, 10, 10, 10, 10, 10, -1006, -1006, -1006, -1006, -1006, -1006, 10, 10, -1006 },
            { -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, 11, 11, 11, 11, 11, 11, 11, 11, -1006, -1006, -1006, -1006, -1006, -1006, 11, 11, -1006 },
            { -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, 12, 12, 12, 12, 12, 12, 12, 12, -1006, -1006, -1006, -1006, -1006, -1006, 12, 12, -1006 },
            { -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, -1006, 7, 7, 7, 7, 7, 7, 7, 7, -1006, -1006, -1006, -1006, -1006, -1006, 7, 7, -1006 },
            { -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, 14, 15, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007, -1007 },
            { 1, 1, -1012, -8, -1012, -7, -1012, -3, -1012, -1012, -1012, -1012, -1012, 31, -1012, -1012, -1012, -1012, -1012, -1012, 17, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, 17, -1012 },
            { 1, 1, -1012, -8, -1012, -7, -1012, -3, -1012, -1012, -1012, -1012, -1012, 31, 15, 15, -1012, -1012, -1012, -1012, 17, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, 17, -1012 },
            { 1, 1, -1012, -8, -1012, -7, -1012, -3, -1012, -1012, -1012, -1012, -1012, -1012, 16, 16, -1012, -1012, -1012, -1012, 17, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, 17, -1012 },
            { -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, 18, 18, -1012, 19, 19, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012 },
            { -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, 19, 19, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012 },
            { 1, 1, -1012, -8, -1012, -7, -1012, -3, -1012, -1012, -1012, -1012, -1012, -1012, 19, 19, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012, -1012 },
            { -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, 21, -1008, -1008, -1008, -1008, -1008, -1008 },
            { -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, 22, -1008, -1008, -1008 },
            { -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, 1, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008, -1008 },
            { -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, 24, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009 },
            { -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, 25, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009 },
            { -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, 26, -1009, -1009, -1009, -1009, -1009 },
            { -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, 1, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009, -1009 },
            { -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, 28, -10010, -10010, -10010 },
            { -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, 29, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010 },
            { -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010, 1, -10010, -10010, -10010, -10010, -10010, -10010, -10010, -10010 },
            { -10, -1001, -10, -10, -10, -10, -10, -10, -4, -10, -10, -10, -10, -10, -10, -10, -10, -10, -10, -10, -10, -10, -10, -10, -10, -10, -10, -10, -10, -10, -10 },
            { -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, 16, 16, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011, -1011 },
        };

        // PORTED_RVA: 0x53432a0
        public string ErrorMessage { get; private set; }

        // PORTED_RVA: 0x53432b0
        public JsonChecker(int maxDepth)
        {
            if (maxDepth < 0)
            {
                throw new ArgumentOutOfRangeException("maxDepth", maxDepth, null);
            }

            _maxDepth = maxDepth;
            _stackKey = new Stack<List<string>>();
            _stackMode = new Stack<Mode>(maxDepth);
        }

        // PORTED_RVA: 0x53438e4
        public bool Check(char[] chars, int length)
        {
            ClearVariables();
            for (int i = 0; i < length; i++)
            {
                _currentChar = chars[i];
                CheckSymbol(_currentChar);
            }

            FinalCheck();
            return string.IsNullOrEmpty(ErrorMessage);
        }

        // PORTED_RVA: 0x5343a20
        private void ClearVariables()
        {
            _state = _start;
            _stackMode.Clear();
            _stackKey.Clear();
            _offset = 0L;
            Push(Mode.Done);
            _currentKey = string.Empty;
            ErrorMessage = string.Empty;
        }

        // PORTED_RVA: 0x5343adc
        private void CheckSymbol(int ch)
        {
            int charClass = GetClassOfChar(ch);
            if (IsErrorCode(charClass))
            {
                OnError(charClass);
            }

            int nextState = _stateTransitionTable[_state, charClass];
            if (IsStateCode(nextState))
            {
                _state = nextState;
            }
            else if (IsActionCode(nextState))
            {
                PerformAction(nextState);
            }
            else
            {
                OnError(nextState);
            }

            _offset++;
        }

        // PORTED_RVA: 0x5343b80
        private void FinalCheck()
        {
            if (_state != _completedAnyElement)
            {
                OnError(_unexpectedEndJson);
            }

            Pop(Mode.Done);
        }

        // PORTED_RVA: 0x5343bb0
        private void Push(Mode mode)
        {
            if (_stackMode.Count >= _maxDepth)
            {
                OnError(_jsonIsTooDepth);
            }

            _stackMode.Push(mode);
        }

        // PORTED_RVA: 0x53440e8
        private void Pop(Mode mode)
        {
            if (_stackMode.Pop() != mode)
            {
                switch (mode)
                {
                    case Mode.Array:
                        OnError(_unexpectedArrayEnd);
                        break;
                    case Mode.Done:
                        OnError(_unexpectedEndJson);
                        break;
                    case Mode.Key:
                        OnError(_unknownError);
                        break;
                    case Mode.Object:
                        OnError(_unexpectedDictionaryEnd);
                        break;
                    default:
                        OnError(_unknownError);
                        break;
                }
            }
        }

        // PORTED_RVA: 0x5343c38
        private int GetClassOfChar(int ch)
        {
            if (ch < 0)
            {
                return _negativeCharCode;
            }

            return ch < 128 ? _asciiClass[ch] : _cEtc;
        }

        // PORTED_RVA: 0x5343dc4
        private void PerformAction(int actionCode)
        {
            switch (actionCode)
            {
                case -10:
                    _currentKey += _currentChar.ToString();
                    break;
                case -9:
                    Pop(Mode.Key);
                    _state = _completedAnyElement;
                    _stackKey.Pop();
                    break;
                case -8:
                    Pop(Mode.Object);
                    _state = _completedAnyElement;
                    _stackKey.Pop();
                    break;
                case -7:
                    Pop(Mode.Array);
                    _state = _completedAnyElement;
                    break;
                case -6:
                    Push(Mode.Key);
                    _state = _object;
                    _stackKey.Push(new List<string>());
                    break;
                case -5:
                    Push(Mode.Array);
                    _state = _array;
                    break;
                case -4:
                    switch (_stackMode.Peek())
                    {
                        case Mode.Array:
                        case Mode.Object:
                            _state = _completedAnyElement;
                            break;
                        case Mode.Key:
                            _state = _colon;
                            if (!IsCurrentKeyUnique())
                            {
                                OnError(_identicalKeys);
                            }

                            _stackKey.Peek().Add(_currentKey);
                            _currentKey = string.Empty;
                            break;
                        default:
                            OnError(_unknownError);
                            break;
                    }
                    break;
                case -3:
                    switch (_stackMode.Peek())
                    {
                        case Mode.Object:
                            Pop(Mode.Object);
                            Push(Mode.Key);
                            _state = _key;
                            break;
                        case Mode.Array:
                            _state = _value;
                            break;
                        default:
                            OnError(_unexpectedComma);
                            break;
                    }
                    break;
                case -2:
                    Pop(Mode.Key);
                    Push(Mode.Object);
                    _state = _value;
                    break;
                default:
                    OnError(_unknownError);
                    break;
            }
        }

        // PORTED_RVA: 0x5344174
        private bool IsCurrentKeyUnique()
        {
            foreach (string key in _stackKey.Peek())
            {
                if (key == _currentKey)
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x5343c84
        private bool IsErrorCode(int code)
        {
            return code <= _errorCodesBoundary;
        }

        // PORTED_RVA: 0x5343db8
        private bool IsActionCode(int code)
        {
            return code > _errorCodesBoundary && code < 0;
        }

        // PORTED_RVA: 0x5343dac
        private bool IsStateCode(int code)
        {
            return code >= 0;
        }

        // PORTED_RVA: 0x5343c90
        private void OnError(int errorCode)
        {
            ErrorMessage = string.Format("Invalid JSON save. By index {0:N0} contains char '{1}'. A possible problem:", _offset, _currentChar);
            if (_decodingErrorCodes.TryGetValue(errorCode, out string detail))
            {
                ErrorMessage = ErrorMessage + " " + detail;
            }
        }
    }
}
