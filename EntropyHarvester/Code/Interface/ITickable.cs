using EntropyHarvester.Code.Gamedata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.Interface
{
    public interface ITickable
    {
        void Tick(GameStateContainer state, double dt);
    }
}
