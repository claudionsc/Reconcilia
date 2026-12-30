using Core.Domain.ValueObjects;

namespace Core.Application.Tests.ValueObjects;

public class TransactionIdentifierTests
{
    [Fact]
    public void Create_ComValorValido_DeveRetornarInstancia()
    {
        // Arrange
        var valor = "TXN-12345";

        // Act
        var resultado = TransactionIdentifier.Create(valor);

        // Assert
        Assert.Equal("TXN-12345", resultado.Value);
    }

    [Fact]
    public void Create_ComEspacosEmBranco_DeveRemoverEspacos()
    {
        // Arrange
        var valor = "  TXN-12345  ";

        // Act
        var resultado = TransactionIdentifier.Create(valor);

        // Assert
        Assert.Equal("TXN-12345", resultado.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Create_ComValorVazioOuBranco_DeveLancarExcecao(string valorInvalido)
    {
        // Act & Assert
        var excecao = Assert.Throws<ArgumentException>(() => TransactionIdentifier.Create(valorInvalido));
        Assert.Contains("não pode ser vazio", excecao.Message);
        Assert.Equal("value", excecao.ParamName);
    }

    [Fact]
    public void Create_ComNull_DeveLancarExcecao()
    {
        // Act & Assert
        var excecao = Assert.Throws<ArgumentException>(() => TransactionIdentifier.Create(null!));
        Assert.Contains("não pode ser vazio", excecao.Message);
    }

    [Fact]
    public void Igualdade_DoisIdentificadoresComMesmoValor_DevemSerIguais()
    {
        // Arrange
        var id1 = TransactionIdentifier.Create("TXN-123");
        var id2 = TransactionIdentifier.Create("TXN-123");

        // Act & Assert
        Assert.Equal(id1, id2);
        Assert.True(id1 == id2);
        Assert.False(id1 != id2);
    }

    [Fact]
    public void Igualdade_DoisIdentificadoresComValoresDiferentes_DevemSerDiferentes()
    {
        // Arrange
        var id1 = TransactionIdentifier.Create("TXN-123");
        var id2 = TransactionIdentifier.Create("TXN-456");

        // Act & Assert
        Assert.NotEqual(id1, id2);
        Assert.True(id1 != id2);
    }

    [Fact]
    public void GetHashCode_DoisIdentificadoresIguais_DevemTerMesmoHashCode()
    {
        // Arrange
        var id1 = TransactionIdentifier.Create("TXN-123");
        var id2 = TransactionIdentifier.Create("TXN-123");

        // Act & Assert
        Assert.Equal(id1.GetHashCode(), id2.GetHashCode());
    }

    [Fact]
    public void ToString_DeveRetornarValor()
    {
        // Arrange
        var id = TransactionIdentifier.Create("TXN-123");

        // Act
        var resultado = id.ToString();

        // Assert
        Assert.Equal("TXN-123", resultado);
    }
}