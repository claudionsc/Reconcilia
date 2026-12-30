namespace Core.Domain.ValueObjects;

public readonly record struct FileHash
{
    public string Value { get; }

    private FileHash(string value) => Value = value;

    public static FileHash Create(string hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
            throw new ArgumentException("Hash não pode ser vazio.", nameof(hex));

        var trimmed = hex.Trim().ToLowerInvariant();
        if (trimmed.Length != 64 || !trimmed.All(c => "0123456789abcdef".Contains(c)))
            throw new ArgumentException("Hash deve ser SHA256 (64 caracteres hexadecimais).", nameof(hex));

        return new FileHash(trimmed);
    }

    public static FileHash FromBytes(byte[] bytes)
    {
        if (bytes is null || bytes.Length != 32)
            throw new ArgumentException("SHA256 deve ter 32 bytes.", nameof(bytes));

        return new FileHash(Convert.ToHexString(bytes).ToLowerInvariant());
    }

    public byte[] ToBytes() => Convert.FromHexString(Value);
}