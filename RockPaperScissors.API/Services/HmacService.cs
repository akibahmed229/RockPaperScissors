using System.Runtime.Serialization.Formatters;
using System.Security.Cryptography;
using System.Text;
using RockPaperScissors.API.Models;

namespace RockPaperScissors.API.Services;

public interface IHmacService
{
    byte[] GenerateSecretKey();
    string CreateCommitment(
            byte[] secretKey,
            Guid roundId,
            GameConfiguration configuration,
            int computerMoveIdx
            );
    bool VerifyCommitment(
            string commitment,
            byte[] secretKey,
            Guid roundId,
            GameConfiguration configuration,
            int computerMoveIdx
            );
}

public class HmacService : IHmacService
{
    public byte[] GenerateSecretKey()
    {
        return RandomNumberGenerator.GetBytes(32);
    }


    public string CreateCommitment(
            byte[] secretKey,
            Guid roundId,
            GameConfiguration configuration,
            int computerMoveIdx
            )
    {
        byte[] payload = CreatePayload(
                roundId,
                configuration,
                computerMoveIdx
                );

        byte[] hash = HMACSHA3_256.HashData(secretKey, payload);

        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public bool VerifyCommitment(
            string commitment,
            byte[] secretKey,
            Guid roundId,
            GameConfiguration configuration,
            int computerMoveIdx
            )
    {
        if (string.IsNullOrWhiteSpace(commitment)) return false;

        byte[] expectedHash;

        try
        {
            expectedHash = Convert.FromHexString(commitment);
        }
        catch (FormatException)
        {
            return false;
        }

        byte[] payload = CreatePayload(
            roundId,
            configuration,
            computerMoveIdx
            );

        byte[] orginalHash = HMACSHA3_256.HashData(secretKey, payload);

        return CryptographicOperations.FixedTimeEquals(
                expectedHash,
                orginalHash
                );
    }


    private static byte[] CreatePayload(
            Guid roundId,
            GameConfiguration configuration,
            int computerMoveIdx
            )
    {
        var payload = new StringBuilder();

        payload.AppendLine(roundId.ToString("N"));
        payload.AppendLine(computerMoveIdx.ToString().ToLowerInvariant());

        foreach (var mv in configuration.Moves)
        {
            string encodeName = Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(mv.Name)
                    )
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
            payload.AppendLine(mv.Id.ToString().ToLowerInvariant());
            payload.AppendLine(":");
            payload.AppendLine(encodeName);
        }

        return Encoding.UTF8.GetBytes(payload.ToString());
    }
}

