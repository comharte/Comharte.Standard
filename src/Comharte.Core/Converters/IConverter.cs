namespace Comharte.Core.Converters;

public interface IConverter<TSource, TTarger>
{
    public bool TryConvert(TSource source, [MaybeNullWhen(false)] out TTarger value);

    public TTarger Convert(TSource source);
}