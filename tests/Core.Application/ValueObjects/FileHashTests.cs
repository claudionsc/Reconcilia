using Core.Domain.ValueObjects;

namespace Core.Application.Tests.ValueObjects;

public class FileHashTests
{
    private const string HashValido = "a591a6d40bf420404a011733cfb7b190d62c65bf0bcda32b57b277d9ad9f146e";
    private static readonly byte[] BytesValidos = Convert.FromHexString(HashValido);

    [Fact]
    public void Create_ComHashValido_DeveRetornarInstancia()
    {
        // Act
        var resultado = FileHash.Create(HashValido);

        // Assert
        Assert.Equal(HashValido, resultado.Value);
    }

    [Fact]
    public void Create_ComHashMaiusculo_DeveConverterParaMinusculo()
    {
        // Arrange
        var hashMaiusculo = HashValido.ToUpperInvariant();

        // Act
        var resultado = FileHash.Create(hashMaiusculo);

        // Assert
        Assert.Equal(HashValido, resultado.Value);
    }

    [Fact]
    public void Create_ComEspacosEmBranco_DeveRemoverEspacos()
    {
        // Arrange
        var hashComEspacos = $"  {HashValido}  ";

        // Act
        var resultado = FileHash.Create(hashComEspacos);

        // Assert
        Assert.Equal(HashValido, resultado.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ComHashVazioOuBranco_DeveLancarExcecao(string hashInvalido)
    {
        // Act & Assert
        var excecao = Assert.Throws<ArgumentException>(() => FileHash.Create(hashInvalido));
        Assert.Contains("não pode ser vazio", excecao.Message);
        Assert.Equal("hex", excecao.ParamName);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("a591a6d40bf420404a011733cfb7b190d62c65bf0bcda32b57b277d9ad9f146")] // 63 chars
    [InlineData("a591a6d40bf420404a011733cfb7b190d62c65bf0bcda32b57b277d9ad9f146ef")] // 65 chars
    [InlineData("g591a6d40bf420404a011733cfb7b190d62c65bf0bcda32b57b277d9ad9f146e")] // char inválido 'g'
    public void Create_ComHashFormatoInvalido_DeveLancarExcecao(string hashInvalido)
    {
        // Act & Assert
        var excecao = Assert.Throws<ArgumentException>(() => FileHash.Create(hashInvalido));
        Assert.Contains("SHA256", excecao.Message);
        Assert.Equal("hex", excecao.ParamName);
    }

    [Fact]
    public void Create_ComNull_DeveLancarExcecao()
    {
        // Act & Assert
        var excecao = Assert.Throws<ArgumentException>(() => FileHash.Create(null!));
        Assert.Contains("não pode ser vazio", excecao.Message);
    }

    [Fact]
    public void FromBytes_ComBytesValidos_DeveRetornarInstancia()
    {
        // Act
        var resultado = FileHash.FromBytes(BytesValidos);

        // Assert
        Assert.Equal(HashValido, resultado.Value);
    }

    [Fact]
    public void FromBytes_ComNull_DeveLancarExcecao()
    {
        // Act & Assert
        var excecao = Assert.Throws<ArgumentException>(() => FileHash.FromBytes(null!));
        Assert.Contains("32 bytes", excecao.Message);
        Assert.Equal("bytes", excecao.ParamName);
    }

    [Fact]
    public void FromBytes_Com31Bytes_DeveLancarExcecao()
    {
        // Act & Assert
        var excecao = Assert.Throws<ArgumentException>(() => FileHash.FromBytes(new byte[31]));
        Assert.Contains("32 bytes", excecao.Message);
    }

    [Fact]
    public void FromBytes_Com33Bytes_DeveLancarExcecao()
    {
        // Act & Assert
        var excecao = Assert.Throws<ArgumentException>(() => FileHash.FromBytes(new byte[33]));
        Assert.Contains("32 bytes", excecao.Message);
    }

    [Fact]
    public void ToBytes_DeveRetornarBytesOriginais()
    {
        // Arrange
        var hash = FileHash.Create(HashValido);

        // Act
        var bytes = hash.ToBytes();

        // Assert
        Assert.Equal(BytesValidos, bytes);
    }

    [Fact]
    public void RoundTrip_Create_ToBytes_FromBytes_DeveManterValor()
    {
        // Arrange
        var original = FileHash.Create(HashValido);

        // Act
        var bytes = original.ToBytes();
        var restaurado = FileHash.FromBytes(bytes);

        // Assert
        Assert.Equal(original.Value, restaurado.Value);
    }

    [Fact]
    public void Igualdade_DoisHashesComMesmoValor_DevemSerIguais()
    {
        // Arrange
        var hash1 = FileHash.Create(HashValido);
        var hash2 = FileHash.Create(HashValido);

        // Act & Assert
        Assert.Equal(hash1, hash2);
        Assert.True(hash1 == hash2);
    }

    [Fact]
    public void Igualdade_DoisHashesComValoresDiferentes_DevemSerDiferentes()
    {
        // Arrange
        var hash1 = FileHash.Create(HashValido);
        var hash2 = FileHash.Create("b591a6d40bf420404a011733cfb7b190d62c65bf0bcda32b57b277d9ad9f146e");

        // Act & Assert
        Assert.NotEqual(hash1, hash2);
    }
}