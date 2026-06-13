namespace UnitConversion.Domain.Exceptions;

public class ConversionException : Exception
{
    public ConversionException(string message)
        : base(message)
    {
    }
}

