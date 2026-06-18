// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.

using System.Text;

namespace Lightning;

public class StringCursor
{
    private string _source;
    private int _position;

    public string source
    {
        get => _source;
        set => _source = value;
    }
    
    public int position
    {
        get => _position;
        set => _position = value;
    }
    
    public StringCursor(string source)
    {
        _source = source;
        _position = 0;
    }

    public StringCursor(string source, int position)
    {
        _source = source;
        _position = position;
    }

    public StringCursor(StringCursor other)
    {
        _source = other._source;
        _position = other._position;
    }

    public static StringCursor Ending(string source)
    {
        return new StringCursor(source, source.Length);
    }

    public StringCursor Clone()
    {
        return new StringCursor(this);
    }

    public override bool Equals(object? obj)
    {
        if (obj is StringCursor other)
        {
            if (other._source != _source) return false;
            return other._position == _position;
        }
        
        return false;
    }

    public override int GetHashCode()
    {
        int hash = _source.GetHashCode() * 3498798 + _position * 234978792;
        
        return hash;
    }

    public int Remaining => _source.Length - _position;
    
    public bool AtLeast(int number)
    {
        if (number == 0) return true;
        return number <= Remaining;
    }
    public string? Literal(string value)
    {
        int l = value.Length;
        if (!AtLeast(l)) return null;

        if (value == _source.Substring(_position, l))
        {
            Advance(l);
            return value;
        }

        return null;
    }
    
    public string Span(StringCursor? bound)
    {
        if (bound == null) bound = Ending(_source);
        
        StringBuilder work = new StringBuilder();
        StringCursor tmp = Clone();

        while (!tmp.Equals(bound))
        {
            work.Append(tmp.Take());
        }

        return work.ToString();
    }
    
    public void SetFrom(StringCursor other)
    {
        _source = other._source;
        _position = other._position;
    }
    public bool IsEnd => _position >= _source.Length;

    public char Current => _source[_position];

    public char Take()
    {
        return _source[_position++];
    }

    public void SkipWhitespace()
    {
        while (_position < _source.Length && char.IsWhiteSpace(_source[_position]))
        {
            _position++;
        }
    }

    public void Advance(int count)
    {
        _position += count;
    }
}