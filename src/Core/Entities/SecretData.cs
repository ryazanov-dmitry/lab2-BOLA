namespace Core.Entities;

public class SecretData
{
    public int Id { get; private set; }
    public int OwnerId { get; private set; }
    public string SecretValue { get; private set; } = string.Empty;

    private SecretData() { }

    public SecretData(int ownerId, string secretValue)
    {
        OwnerId = ownerId;
        SecretValue = secretValue;
    }
}
