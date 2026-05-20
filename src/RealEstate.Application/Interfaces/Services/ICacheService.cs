namespace RealEstate.Application.Interfaces.Services;

public interface ICacheService
{
    T? Get<T>(string key);
    void Set<T>(string key, T value, TimeSpan expiration);
    void Remove(string key);
    void RemoveByPrefix(string prefix);
}
