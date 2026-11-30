using StudyScope.Core.Resources;

namespace StudyScope.Core.Common;

/// <summary>
/// Ein neuer API-Schlüssel kann nicht geschützt gespeichert werden, weil der Linux-Schlüsselbund gesperrt ist
/// (Entsperren abgebrochen). Der Schlüssel wird dann bewusst nicht im schwächeren Rückfall gespeichert.
/// </summary>
public sealed class KeyringLockedException : InvalidOperationException
{
    public KeyringLockedException() : base(CoreStrings.Secret_KeyringLockedNotSaved)
    {
    }
}
