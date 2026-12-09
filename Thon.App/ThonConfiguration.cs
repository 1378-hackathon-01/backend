using Thon.App.Exceptions;

namespace Thon.App;

public class ThonConfiguration
{
    public ThonConfigurationInitialization Initialization { get; }

    public ThonConfigurationStorage Storage { get; }

    public ThonConfigurationHasher Hasher { get; }

    public ThonConfigurationNotifications Notifications { get; }

    public ThonConfiguration(
        ThonConfigurationStorage storage,
        ThonConfigurationHasher hasher,
        ThonConfigurationInitialization initializaiton,
        ThonConfigurationNotifications notifications)
    {
        ThonArgumentException.ThrowIfNull(hasher);
        ThonArgumentException.ThrowIfNull(storage);
        ThonArgumentException.ThrowIfNull(initializaiton);
        ThonArgumentException.ThrowIfNull(notifications);

        Initialization = initializaiton;
        Storage = storage;
        Hasher = hasher;
        Notifications = notifications;
    }
}
