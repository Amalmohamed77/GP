namespace HealthSync.Core.Interfaces;

public interface IQrGeneratorService
{
    Task<byte[]> GenerateQrAsync(string token);
}