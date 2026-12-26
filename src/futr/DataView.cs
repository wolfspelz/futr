namespace futr;

/// <summary>The three views of the data. Entries with verifiedBy are verified, all others are only researched.</summary>
public enum DataView
{
    /// <summary>Only entries a human verified. The default and what the site stands for.</summary>
    Verified,
    /// <summary>Only entries that are researched but not verified yet.</summary>
    Unverified,
    /// <summary>Both.</summary>
    All,
}
