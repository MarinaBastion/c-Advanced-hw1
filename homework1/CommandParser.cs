using System;
public static class CommandParser
{

    public static ResultStruct Parse(byte[] data)
    {
        ReadOnlySpan<byte> span = data.AsSpan().TrimEnd((byte)'\r').TrimEnd((byte)'\n').Trim((byte)' ');
        ReadOnlySpan<byte> key = null;
        ReadOnlySpan<byte> command  = null;
        ReadOnlySpan<byte> value = null;

        int index1 = span.IndexOf((byte)' ');  
        if (!(index1 == -1))
        {
            command = span.Slice(0, index1); 
            ReadOnlySpan<byte> rest = span.Slice(index1).Trim((byte)' ');
            int index2 = rest.IndexOf((byte)' '); 
            if (!(index2 == -1))
            {
                key = rest.Slice(0, index2); 
                value = rest.Slice(index2).Trim((byte)' ');
            }
            else
            {
                key = span.Slice(index1).Trim((byte)' ');
                value =  ReadOnlySpan<byte>.Empty;               
            }
        }
        else
        {
            return default;
        }
        return new ResultStruct{ Command = command,Key =  key, Value = value};
    }
}

public ref struct ResultStruct
{
    public ReadOnlySpan<byte> Command { get; init; }
    public ReadOnlySpan<byte> Key { get; init; }
    public ReadOnlySpan<byte> Value { get; init; }
}


// Пункт 5. Написание Unit-тестов для парсера
// Создайте проект с юнит-тестами на xUnit. Напишите тесты для CommandParser, которые проверяют следующие сценарии:
// Корректный разбор команды SET с тремя аргументами.
// Корректный разбор команды GET с двумя аргументами.
// Обработка некорректной команды (например, без ключа).
// Обработка команды с лишними пробелами между аргументами.