using Core.Domain.Enums;
using Core.Domain.Records;
using Core.Domain.Services;
using Core.Domain.ValueObjects;

namespace Core.Application.Tests.Services;

public class ReconciliationMatcherServiceTests
{
    private readonly ReconciliationMatcherService _matcher = new();
    private static readonly TransactionIdentifier Id1 = TransactionIdentifier.Create("TXN-001");
    private static readonly TransactionIdentifier Id2 = TransactionIdentifier.Create("TXN-002");
    private static readonly TransactionIdentifier Id3 = TransactionIdentifier.Create("TXN-003");

    private static InternalRecord Int(TransactionIdentifier id, decimal amount, int line = 1)
        => new(id, Money.From(amount), line);

    private static ExternalRecord Ext(TransactionIdentifier id, decimal amount, int line = 1)
        => new(id, Money.From(amount), line);

    [Fact]
    public void Match_ExactMatch_DeveRetornarMatched()
    {
        // Arrange
        var internalRecords = new[] { Int(Id1, 100m) };
        var externalRecords = new[] { Ext(Id1, 100m) };

        // Act
        var result = _matcher.Match(internalRecords, externalRecords);

        // Assert
        Assert.Single(result);
        Assert.Equal(Id1, result[0].TransactionIdentifier);
        Assert.Equal(Money.From(100m), result[0].InternalAmount);
        Assert.Equal(Money.From(100m), result[0].ExternalAmount);
    }

    [Fact]
    public void Match_Divergent_DeveRetornarDivergent()
    {
        // Arrange
        var internalRecords = new[] { Int(Id1, 100m) };
        var externalRecords = new[] { Ext(Id1, 90m) };

        // Act
        var result = _matcher.Match(internalRecords, externalRecords);

        // Assert
        Assert.Single(result);
        Assert.Equal(Money.From(100m), result[0].InternalAmount);
        Assert.Equal(Money.From(90m), result[0].ExternalAmount);
    }

    [Fact]
    public void Match_MissingExternal_DeveRetornarMissingExternal()
    {
        // Arrange
        var internalRecords = new[] { Int(Id1, 100m) };
        var externalRecords = Array.Empty<ExternalRecord>();

        // Act
        var result = _matcher.Match(internalRecords, externalRecords);

        // Assert
        Assert.Single(result);
        Assert.Equal(Id1, result[0].TransactionIdentifier);
        Assert.Equal(Money.From(100m), result[0].InternalAmount);
        Assert.Null(result[0].ExternalAmount);
    }

    [Fact]
    public void Match_MissingInternal_DeveRetornarMissingInternal()
    {
        // Arrange
        var internalRecords = Array.Empty<InternalRecord>();
        var externalRecords = new[] { Ext(Id1, 100m) };

        // Act
        var result = _matcher.Match(internalRecords, externalRecords);

        // Assert
        Assert.Single(result);
        Assert.Equal(Id1, result[0].TransactionIdentifier);
        Assert.Null(result[0].InternalAmount);
        Assert.Equal(Money.From(100m), result[0].ExternalAmount);
    }

    [Fact]
    public void Match_DuplicateNoInterno_DeveMarcarExtrasComoDuplicate()
    {
        // Arrange
        var internalRecords = new[]
        {
            Int(Id1, 100m, 1),
            Int(Id1, 100m, 2)  // duplicado
        };
        var externalRecords = new[] { Ext(Id1, 100m, 1) };

        // Act
        var result = _matcher.Match(internalRecords, externalRecords);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, r => r.Status == ReconciliationItemStatus.Matched);
        Assert.Contains(result, r => r.Status == ReconciliationItemStatus.Duplicate);
    }

    [Fact]
    public void Match_DuplicateNoExterno_DeveMarcarExtrasComoDuplicate()
    {
        // Arrange
        var internalRecords = new[] { Int(Id1, 100m, 1) };
        var externalRecords = new[]
        {
            Ext(Id1, 100m, 1),
            Ext(Id1, 100m, 2)  // duplicado
        };

        // Act
        var result = _matcher.Match(internalRecords, externalRecords);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, r => r.Status == ReconciliationItemStatus.Matched);
        Assert.Contains(result, r => r.Status == ReconciliationItemStatus.Duplicate);
    }

    [Fact]
    public void Match_DuplicatesAmbosLados_DeveParearEMarcarExtras()
    {
        // Arrange
        var internalRecords = new[]
        {
            Int(Id1, 100m, 1),
            Int(Id1, 100m, 2),
            Int(Id1, 100m, 3)
        };
        var externalRecords = new[]
        {
            Ext(Id1, 100m, 1),
            Ext(Id1, 100m, 2)
        };

        // Act
        var result = _matcher.Match(internalRecords, externalRecords);

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal(2, result.Count(r => r.Status == ReconciliationItemStatus.Matched));
        Assert.Equal(1, result.Count(r => r.Status == ReconciliationItemStatus.Duplicate));
    }

    [Fact]
    public void Match_MultiplosIds_DeveProcessarTodosIndependentemente()
    {
        // Arrange
        var internalRecords = new[]
        {
            Int(Id1, 100m),
            Int(Id2, 200m),
            Int(Id3, 300m)
        };
        var externalRecords = new[]
        {
            Ext(Id1, 100m),      // Matched
            Ext(Id2, 250m),      // Divergent
            // Id3 missing external
        };

        // Act
        var result = _matcher.Match(internalRecords, externalRecords);

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Contains(result, r => r.TransactionIdentifier == Id1 && r.Status == ReconciliationItemStatus.Matched);
        Assert.Contains(result, r => r.TransactionIdentifier == Id2 && r.Status == ReconciliationItemStatus.Divergent);
        Assert.Contains(result, r => r.TransactionIdentifier == Id3 && r.Status == ReconciliationItemStatus.MissingExternal);
    }

    [Fact]
    public void Match_ListasVazias_DeveRetornarVazio()
    {
        // Act
        var result = _matcher.Match(Array.Empty<InternalRecord>(), Array.Empty<ExternalRecord>());

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void Match_ComNull_DeveLancarExcecao()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _matcher.Match(null!, []));
        Assert.Throws<ArgumentNullException>(() => _matcher.Match([], null!));
    }
}