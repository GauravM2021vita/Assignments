namespace UnitConversion.Domain.Exceptions;

public sealed class UnsupportedConversionException : ConversionException
{
    public UnsupportedConversionException(string message)
        : base(message)
    {
    }
}

