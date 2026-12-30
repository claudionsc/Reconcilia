using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.ValueObjects;

namespace Core.Application.Tests.Entities;

public class ReconciliationTests
{
    private static readonly TransactionIdentifier IdTxn1 = TransactionIdentifier.Create("TXN-001");
    private static readonly TransactionIdentifier IdTxn2 = TransactionIdentifier.Create("TXN-002");
    private static readonly FileHash HashValido = FileHash.Create("a591a6d40bf420404a011733cfb7b190d62c65bf0bcda32b57b277d9ad9f146e");

    private static ImportBatch CriarBatchInterno() => new(Guid.NewGuid(), "interno.csv", HashValido, ImportBatchType.Internal, 10);
    private static ImportBatch CriarBatchExterno() => new(Guid.NewGuid(), "externo.csv", HashValido, ImportBatchType.External, 10);

    [Fact]
    public void Construtor_DeveCriarReconciliacaoPendente()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var recon = new Reconciliation(id);

        // Assert
        Assert.Equal(id, recon.Id);
        Assert.Equal(ReconciliationStatus.Pending, recon.Status);
        Assert.Null(recon.InternalBatch);
        Assert.Null(recon.ExternalBatch);
        Assert.NotNull(recon.Items);
        Assert.Empty(recon.Items);
        Assert.True(recon.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void SetImportBatches_ComBatchesValidos_DeveAtribuir()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        var batchInterno = CriarBatchInterno();
        var batchExterno = CriarBatchExterno();

        // Act
        recon.SetImportBatches(batchInterno, batchExterno);

        // Assert
        Assert.Equal(batchInterno, recon.InternalBatch);
        Assert.Equal(batchExterno, recon.ExternalBatch);
    }

    [Fact]
    public void SetImportBatches_QuandoStatusNaoPending_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno());
        recon.StartProcessing(); // Status = Processing

        // Act & Assert
        var excecao = Assert.Throws<InvalidOperationException>(() =>
            recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno()));
        Assert.Contains("pendentes", excecao.Message);
    }

    [Fact]
    public void SetImportBatches_QuandoJaAtribuidos_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno());

        // Act & Assert
        var excecao = Assert.Throws<InvalidOperationException>(() =>
            recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno()));
        Assert.Contains("já foram atribuídos", excecao.Message);
    }

    [Fact]
    public void SetImportBatches_PrimeiroBatchNaoInterno_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        var batchExterno = CriarBatchExterno();

        // Act & Assert
        var excecao = Assert.Throws<InvalidOperationException>(() =>
            recon.SetImportBatches(batchExterno, CriarBatchInterno()));
        Assert.Contains("interno", excecao.Message);
    }

    [Fact]
    public void SetImportBatches_SegundoBatchNaoExterno_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        var batchInterno = CriarBatchInterno();

        // Act & Assert
        var excecao = Assert.Throws<InvalidOperationException>(() =>
            recon.SetImportBatches(batchInterno, batchInterno));
        Assert.Contains("externo", excecao.Message);
    }

    [Fact]
    public void SetImportBatches_ComBatchInternoNulo_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());

        // Act & Assert
        var excecao = Assert.Throws<ArgumentNullException>(() =>
            recon.SetImportBatches(null!, CriarBatchExterno()));
        Assert.Equal("internalBatch", excecao.ParamName);
    }

    [Fact]
    public void SetImportBatches_ComBatchExternoNulo_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());

        // Act & Assert
        var excecao = Assert.Throws<ArgumentNullException>(() =>
            recon.SetImportBatches(CriarBatchInterno(), null!));
        Assert.Equal("externalBatch", excecao.ParamName);
    }

    [Fact]
    public void AddItem_ComItemValido_DeveAdicionar()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        var item = ReconciliationItem.CreateMatched(IdTxn1, 100m);

        // Act
        recon.AddItem(item);

        // Assert
        Assert.Single(recon.Items);
        Assert.True(recon.Items.ContainsKey(IdTxn1));
        Assert.Equal(item, recon.Items[IdTxn1]);
    }

    [Fact]
    public void AddItem_DeveDefinirReconciliationIdNoItem()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        var reconId = recon.Id;
        var item = ReconciliationItem.CreateMatched(IdTxn1, 100m);

        // Act
        recon.AddItem(item);

        // Assert
        Assert.Equal(reconId, item.ReconciliationId);
    }

    [Fact]
    public void AddItem_ComTransacaoDuplicada_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        var item1 = ReconciliationItem.CreateMatched(IdTxn1, 100m);
        var item2 = ReconciliationItem.CreateMatched(IdTxn1, 200m);

        recon.AddItem(item1);

        // Act & Assert
        var excecao = Assert.Throws<ArgumentException>(() => recon.AddItem(item2));
        Assert.Contains("TXN-001", excecao.Message);
        Assert.Contains("já existe", excecao.Message);
    }

    [Fact]
    public void AddItem_QuandoStatusNaoPending_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno());
        recon.StartProcessing();

        var item = ReconciliationItem.CreateMatched(IdTxn1, 100m);

        // Act & Assert
        var excecao = Assert.Throws<InvalidOperationException>(() => recon.AddItem(item));
        Assert.Contains("não pendente", excecao.Message);
    }

    [Fact]
    public void AddItem_MultiplosItens_DeveAdicionarTodos()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        var item1 = ReconciliationItem.CreateMatched(IdTxn1, 100m);
        var item2 = ReconciliationItem.CreateMatched(IdTxn2, 200m);

        // Act
        recon.AddItem(item1);
        recon.AddItem(item2);

        // Assert
        Assert.Equal(2, recon.Items.Count);
        Assert.True(recon.Items.ContainsKey(IdTxn1));
        Assert.True(recon.Items.ContainsKey(IdTxn2));
    }

    [Fact]
    public void StartProcessing_ComBatchesValidos_DeveMudarParaProcessing()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno());

        // Act
        recon.StartProcessing();

        // Assert
        Assert.Equal(ReconciliationStatus.Processing, recon.Status);
    }

    [Fact]
    public void StartProcessing_SemBatches_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());

        // Act & Assert
        var excecao = Assert.Throws<InvalidOperationException>(() => recon.StartProcessing());
        Assert.Contains("obrigatórios", excecao.Message);
    }

    [Fact]
    public void StartProcessing_QuandoNaoPending_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno());
        recon.StartProcessing();

        // Act & Assert
        var excecao = Assert.Throws<InvalidOperationException>(() => recon.StartProcessing());
        Assert.Contains("pendentes", excecao.Message);
    }

    [Fact]
    public void Complete_QuandoProcessing_DeveMudarParaCompleted()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno());
        recon.StartProcessing();

        // Act
        recon.Complete();

        // Assert
        Assert.Equal(ReconciliationStatus.Completed, recon.Status);
    }

    [Fact]
    public void Complete_QuandoNaoProcessing_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno());

        // Act & Assert (ainda Pending)
        var excecao = Assert.Throws<InvalidOperationException>(() => recon.Complete());
        Assert.Contains("em processamento", excecao.Message);
    }

    [Fact]
    public void Complete_QuandoCompleted_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno());
        recon.StartProcessing();
        recon.Complete();

        // Act & Assert
        var excecao = Assert.Throws<InvalidOperationException>(() => recon.Complete());
        Assert.Contains("processamento", excecao.Message);
    }

    [Fact]
    public void Fail_ComMotivo_DeveMudarParaFailed()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno());
        recon.StartProcessing();

        // Act
        recon.Fail("Erro ao processar arquivo");

        // Assert
        Assert.Equal(ReconciliationStatus.Failed, recon.Status);
    }

    [Fact]
    public void Fail_ComMotivoVazio_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno());
        recon.StartProcessing();

        // Act & Assert
        var excecao = Assert.Throws<ArgumentException>(() => recon.Fail(""));
        Assert.Equal("reason", excecao.ParamName);
    }

    [Fact]
    public void Fail_QuandoCompleted_DeveLancarExcecao()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno());
        recon.StartProcessing();
        recon.Complete();

        // Act & Assert
        var excecao = Assert.Throws<InvalidOperationException>(() => recon.Fail("Erro"));
        Assert.Contains("concluída", excecao.Message);
    }

    [Fact]
    public void Items_DeveRetornarDictionaryImutavel()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        var item = ReconciliationItem.CreateMatched(IdTxn1, 100m);

        // Act
        recon.AddItem(item);
        var items = recon.Items;

        // Assert
        Assert.IsAssignableFrom<IReadOnlyDictionary<TransactionIdentifier, ReconciliationItem>>(items);
        Assert.Single(items);
    }

    [Fact]
    public void Status_DeveTransitarCorretamente_Pending_Processing_Completed()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno());

        // Act & Assert
        Assert.Equal(ReconciliationStatus.Pending, recon.Status);

        recon.StartProcessing();
        Assert.Equal(ReconciliationStatus.Processing, recon.Status);

        recon.Complete();
        Assert.Equal(ReconciliationStatus.Completed, recon.Status);
    }

    [Fact]
    public void Status_DeveTransitarCorretamente_Pending_Processing_Failed()
    {
        // Arrange
        var recon = new Reconciliation(Guid.NewGuid());
        recon.SetImportBatches(CriarBatchInterno(), CriarBatchExterno());

        // Act & Assert
        Assert.Equal(ReconciliationStatus.Pending, recon.Status);

        recon.StartProcessing();
        Assert.Equal(ReconciliationStatus.Processing, recon.Status);

        recon.Fail("Erro");
        Assert.Equal(ReconciliationStatus.Failed, recon.Status);
    }
}