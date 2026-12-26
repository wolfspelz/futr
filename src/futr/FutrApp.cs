namespace futr;

public class FutrApp
{
    public const string ViewCookie = "futr-view";
    public const string ViewParameter = "view";

    public FutrConfig Config = new();
    public ICallbackLogger Log = new NullCallbackLogger();

    // One state of the data per view and one with everything (index 3). Only Verified is loaded at the start,
    // the others when someone asks for them. A stale one is loaded again the next time it is used.
    private const int FullIndex = 3;
    private readonly FutrData[] _data = { new(DataView.Verified), new(DataView.Unverified), new(DataView.All), new(null) };
    private readonly bool[] _loaded = { true, false, false, false };
    private readonly object _lock = new();

    private static readonly AsyncLocal<DataView> _view = new();

    /// <summary>The view of the current request, set by UseDataView. Verified outside of requests.</summary>
    public static DataView CurrentView
    {
        get => _view.Value;
        set => _view.Value = value;
    }

    /// <summary>The data of the view of the current request.</summary>
    public FutrData Data => Get((int)CurrentView);

    /// <summary>All entries, verified or not, rejected too. For the tools that work on the files.</summary>
    public FutrData Full => Get(FullIndex);

    public FutrData View(DataView view) => Get((int)view);

    // The data folder is the one the Verified state was loaded from (Program at the start, tests later).
    private FutrData Verified => _data[(int)DataView.Verified];

    private FutrData Get(int index)
    {
        if (_loaded[index]) {
            return _data[index];
        }
        lock (_lock) {
            if (!_loaded[index]) {
                // a new object: requests that still read the old one are not disturbed
                var data = new FutrData(_data[index].View) { Log = Verified.Log };
                data.Load(Verified.FolderPath);
                _data[index] = data;
                _loaded[index] = true;
            }
            return _data[index];
        }
    }

    /// <summary>The files changed. Every state is read again when it is used the next time.</summary>
    public void Reload()
    {
        lock (_lock) {
            for (var i = 0; i < _loaded.Length; i++) {
                _loaded[i] = false;
            }
        }
    }

    public static string ViewName(DataView view) => view.ToString().ToLowerInvariant();

    public static DataView? ParseView(string? name)
    {
        return (name ?? "").Trim().ToLowerInvariant() switch {
            "verified" => DataView.Verified,
            "unverified" => DataView.Unverified,
            "all" => DataView.All,
            _ => null,
        };
    }
}
