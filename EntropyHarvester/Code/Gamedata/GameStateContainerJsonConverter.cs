using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.Gamedata
{
    public class GameStateContainerJsonConverter : JsonConverter<GameStateContainer>
    {
        public override GameStateContainer? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            throw new NotImplementedException();
        }

        public override void Write(Utf8JsonWriter writer, GameStateContainer value, JsonSerializerOptions options)
        {
            throw new NotImplementedException();
        }
    }
}
