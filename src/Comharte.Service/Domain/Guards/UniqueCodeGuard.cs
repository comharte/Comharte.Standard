namespace Comharte.Service.Domain.Guards;

public class UniqueCodeGuard
{
    public static implicit operator string(UniqueCodeGuard guard) => guard._value;

    public static implicit operator UniqueCodeGuard(string value) => new(value);

    private const int MaxLength = 64;

    private readonly string _value;

    private readonly bool _isUnique;

    public UniqueCodeGuard(string value, bool isUnique)
    {
        _value = value;
        _isUnique = isUnique;

        ThrowIfInvalid();
    }

    public UniqueCodeGuard(string value)
        : this(value, true)
    { }

    public void ThrowIfInvalid()
    {
        if (!_isUnique)
        {
            throw new DomainException("UNIQUE_CODE_ALREADY_EXISTS");
        }

        if (!CodeValidation.IsValid(_value))
        {
            throw new DomainException("INVALID_UNIQUE_CODE");
        }

        if (_value.Length > MaxLength)
        {
            throw new DomainException($"UNIQUE_CODE_TOO_LONG_MAX");
        }
    }
}