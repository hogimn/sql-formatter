using System;
using System.Collections.Generic;
using System.Globalization;

namespace SQL.Formatter.Core
{
    public abstract class Params
    {
        public static readonly Params Empty = new Empty();

        public abstract bool IsEmpty();

        public abstract object Get();

        public abstract object GetByName(string key);

        public static Params Of<T>(Dictionary<string, T> parameters)
        {
            return new NamedParams<T>(parameters);
        }

        public static Params Of<T>(List<T> parameters)
        {
            return new IndexedParams<T>(parameters.ToArray());
        }

        internal virtual Params ForFormatting() => this;

        internal virtual object GetNumbered(Token token) => IsEmpty() ? token.Value : GetByName(token.Key);

        public object Get(Token token)
        {
            if (token.IsNumberedPlaceholder && !string.IsNullOrEmpty(token.Key))
            {
                return GetNumbered(token);
            }

            if (IsEmpty())
            {
                return token.Value;
            }

            if (!(token.Key == null || string.IsNullOrEmpty(token.Key)))
            {
                return GetByName(token.Key);
            }

            return Get();
        }
    }

    internal class NamedParams<T> : Params
    {
        private readonly Dictionary<string, T> _parameters;

        public NamedParams(Dictionary<string, T> parameters)
        {
            _parameters = parameters;
        }

        public override bool IsEmpty()
        {
            return _parameters.Count == 0;
        }

        public override object Get()
        {
            return null;
        }

        public override object GetByName(string key)
        {
            return _parameters[key];
        }

        public override string ToString()
        {
            return _parameters.ToString();
        }
    }

    internal class IndexedParams<T> : Params
    {
        private readonly T[] _parameters;
        private int _position;

        public IndexedParams(T[] parameters)
        {
            _parameters = parameters;
        }

        public override bool IsEmpty()
        {
            return _position >= _parameters.Length;
        }

        internal override Params ForFormatting() => new IndexedParams<T>(_parameters);

        internal override object GetNumbered(Token token)
        {
            if (!int.TryParse(token.Key, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
                || number < 1)
            {
                return token.Value;
            }

            // An anonymous SQLite parameter follows the highest parameter number seen so far.
            if (token.Value[0] == '?')
            {
                _position = Math.Max(_position, number);
            }

            return number <= _parameters.Length ? (object)_parameters[number - 1] : token.Value;
        }

        public override object Get()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("No positional parameters remain.");
            }

            return _parameters[_position++];
        }

        public override object GetByName(string key)
        {
            return null;
        }

        public override string ToString()
        {
            return typeof(Queue<T>).ToString();
        }
    }

    internal class Empty : Params
    {
        public override bool IsEmpty()
        {
            return true;
        }

        public override object Get()
        {
            return null;
        }

        public override object GetByName(string key)
        {
            return null;
        }

        public override string ToString()
        {
            return "[]";
        }
    }
}
