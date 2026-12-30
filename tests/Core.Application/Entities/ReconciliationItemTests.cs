using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.ValueObjects;

namespace Core.Application.Tests.Entities;

public class ReconciliationItemTests
{
    private static readonly TransactionIdentifier IdentificadorValido = TransactionIdentifier.Create("TXN-123");

    [Fact]
    public void CreateMatched_DeveCriarItemComStatusMatched()
    {
        // Arrange
        var valor = 100.50m;

        // Act
        var item = ReconciliationItem.CreateMatched(IdentificadorValido, valor);

        // Assert
        Assert.Equal(IdentificadorValido, item.TransactionIdentifier);
        Assert.Equal(valor, item.InternalAmount);
        Assert.Equal(valor, item.ExternalAmount);
        Assert.Equal(ReconciliationItemStatus.Matched, item.Status);
        Assert.NotEqual(Guid.Empty, item.Id);
        Assert.Equal(Guid.Empty, item.ReconciliationId); // Não definido até ser adicionado à reconciliação
    }

    [Fact]
    public void CreateDivergent_ComValoresDiferentes_DeveCriarItemComStatusDivergent()
    {
        // Arrange
        var valorInterno = 100.50m;
        var valorExterno = 100.00m;

        // Act
        var item = ReconciliationItem.CreateDivergent(IdentificadorValido, valorInterno, valorExterno);

        // Assert
        Assert.Equal(IdentificadorValido, item.TransactionIdentifier);
        Assert.Equal(valorInterno, item.InternalAmount);
        Assert.Equal(valorExterno, item.ExternalAmount);
        Assert.Equal(ReconciliationItemStatus.Divergent, item.Status);
    }

    [Fact]
    public void CreateDivergent_ComValoresIguais_DeveLancarExcecao()
    {
        // Arrange
        var valor = 100.00m;

        // Act & Assert
        var excecao = Assert.Throws<ArgumentException>(() =>
            ReconciliationItem.CreateDivergent(IdentificadorValido, valor, valor));
        Assert.Equal("Os valores devem ser diferentes.", excecao.Message);
    }

    [Fact]
    public void CreateMissingInternal_DeveCriarItemComApenasValorExterno()
    {
        // Arrange
        var valorExterno = 250.00m;

        // Act
        var item = ReconciliationItem.CreateMissingInternal(IdentificadorValido, valorExterno);

        // Assert
        Assert.Equal(IdentificadorValido, item.TransactionIdentifier);
        Assert.Null(item.InternalAmount);
        Assert.Equal(valorExterno, item.ExternalAmount);
        Assert.Equal(ReconciliationItemStatus.MissingInternal, item.Status);
    }

    [Fact]
    public void CreateMissingInternal_ComValorNegativo_DeveLancarExcecao()
    {
        // Act & Assert
        var excecao = Assert.Throws<ArgumentOutOfRangeException>(() =>
            ReconciliationItem.CreateMissingInternal(IdentificadorValido, -10m));
        Assert.Equal("externalAmount", excecao.ParamName);
    }

    [Fact]
    public void CreateMissingExternal_DeveCriarItemComApenasValorInterno()
    {
        // Arrange
        var valorInterno = 300.00m;

        // Act
        var item = ReconciliationItem.CreateMissingExternal(IdentificadorValido, valorInterno);

        // Assert
        Assert.Equal(IdentificadorValido, item.TransactionIdentifier);
        Assert.Equal(valorInterno, item.InternalAmount);
        Assert.Null(item.ExternalAmount);
        Assert.Equal(ReconciliationItemStatus.MissingExternal, item.Status);
    }

    [Fact]
    public void CreateMissingExternal_ComValorNegativo_DeveLancarExcecao()
    {
        // Act & Assert
        var excecao = Assert.Throws<ArgumentOutOfRangeException>(() =>
            ReconciliationItem.CreateMissingExternal(IdentificadorValido, -10m));
        Assert.Equal("internalAmount", excecao.ParamName);
    }

    [Fact]
    public void CreateDuplicate_DeveCriarItemComStatusDuplicate()
    {
        // Arrange
        var interno = 100m;
        var externo = 100m;

        // Act
        var item = ReconciliationItem.CreateDuplicate(IdentificadorValido, interno, externo);

        // Assert
        Assert.Equal(IdentificadorValido, item.TransactionIdentifier);
        Assert.Equal(interno, item.InternalAmount);
        Assert.Equal(externo, item.ExternalAmount);
        Assert.Equal(ReconciliationItemStatus.Duplicate, item.Status);
    }

    [Fact]
    public void CreateInvalid_DeveCriarItemComStatusInvalid()
    {
        // Act
        var item = ReconciliationItem.CreateInvalid(IdentificadorValido, "Formato inválido");

        // Assert
        Assert.Equal(IdentificadorValido, item.TransactionIdentifier);
        Assert.Null(item.InternalAmount);
        Assert.Null(item.ExternalAmount);
        Assert.Equal(ReconciliationItemStatus.Invalid, item.Status);
    }

    [Fact]
    public void ReconciliationId_DeveSerVazioAteSerDefinido()
    {
        // Arrange
        var item = ReconciliationItem.CreateMatched(IdentificadorValido, 100m);

        // Assert
        Assert.Equal(Guid.Empty, item.ReconciliationId);
    }
}