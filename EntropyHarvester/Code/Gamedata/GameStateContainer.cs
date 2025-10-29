using EntropyHarvester.Code.Autobuyer;
using EntropyHarvester.Code.Interface;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Upgrade;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;
using Newtonsoft.Json;
using System.Collections;

namespace EntropyHarvester.Code.Gamedata;

[JsonObject]
public partial class GameStateContainer : IEnumerable<GameAmount>, ICollection<GameAmount>
{
    public ResourceState Resources { get; set; }
    public AutobuyerState AutoBuyers { get; set; }
    public UpgradeState Upgrades { get; set; }
    public PrestigeState Prestiges { get; set; }

    public int Count => Resources.Count + AutoBuyers.Count + Upgrades.Count + Prestiges.Count;

    public bool IsReadOnly => false;

    [JsonIgnore]
    private readonly List<ITickable> _tickables = [];

    public GameStateContainer()
    {
        Resources = [];
        Prestiges = [];
        AutoBuyers = [];
        Upgrades = [];
    }

    public void Initialize()
    {
        Resources.Initialize();
        AutoBuyers.Initialize();
        Upgrades.Initialize();
        Prestiges.Initialize();

        _tickables.Add(Resources);
        _tickables.Add(AutoBuyers);
        _tickables.Add(Prestiges);

        foreach (GameAmount amount in this)
        {
            amount.InitGameState(this);
        }
    }

    public void Tick(double dt)
    {
        foreach (ITickable t in _tickables)
        {
            t.Tick(this, dt);
        }
    }

    public GameAmount GetGameAmountByKey(string key) => this.First(a => a.Key == key);

    public IEnumerator<GameAmount> GetEnumerator() => Resources.Cast<GameAmount>()
        .Concat(AutoBuyers.Cast<GameAmount>())
        .Concat(Upgrades.Cast<GameAmount>())
        .Concat(Prestiges.Cast<GameAmount>()).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public void Add(GameAmount item)
    {
        switch (item)
        {
            case ResourceAmount r:
                Resources.Add(r);
                break;
            case UpgradeAmount u:
                Upgrades.Add(u);
                break;
            case AutobuyerAmount a:
                AutoBuyers.Add(a);
                break;
            case PrestigeAmount p:
                Prestiges.Add(p);
                break;
            default:
                break;
        }
    }

    public void Clear()
    {
        Resources.Clear();
        Upgrades.Clear();
        AutoBuyers.Clear();
        Prestiges.Clear();
    }

    public bool Contains(GameAmount item) => 
        Resources.Contains(item) || 
        Upgrades.Contains(item) || 
        AutoBuyers.Contains(item) || 
        Prestiges.Contains(item);

    public void CopyTo(GameAmount[] array, int arrayIndex)
    {
        GameAmount[] res = [.. Resources, .. Upgrades, .. Prestiges, .. AutoBuyers];

        res.CopyTo(array, arrayIndex);
    }

    public bool Remove(GameAmount item) => item switch
    {
        ResourceAmount r => Resources.Remove(r),
        UpgradeAmount u => Upgrades.Remove(u),
        AutobuyerAmount a => AutoBuyers.Remove(a),
        PrestigeAmount p => Prestiges.Remove(p),
        _ => false,
    };
}
