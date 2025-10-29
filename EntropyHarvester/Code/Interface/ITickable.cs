using EntropyHarvester.Code.Gamedata;

namespace EntropyHarvester.Code.Interface;

public interface ITickable
{
    void Tick(GameStateContainer state, double dt);
}
