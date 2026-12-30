namespace Core.Application.Features.Reconciliations.Commands;

public sealed record ReceivedFile(string FileName, byte[] Content);

public sealed record CreateReconciliationCommand(ReceivedFile InternalFile, ReceivedFile ExternalFile);
