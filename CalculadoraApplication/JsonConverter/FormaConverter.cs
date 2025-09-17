using CalculadoraApplication.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CalculadoraApplication.JsonConverter
{
    public class FormaConverter : JsonConverter<object>
    {
        public override object? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;

            if (!root.TryGetProperty("tipo", out var tipoProp))
                throw new JsonException("Campo 'tipo' é obrigatório.");

            var tipo = tipoProp.GetString()?.ToLower();

            return tipo switch
            {
                "circulo" => JsonSerializer.Deserialize<Circulo>(root.GetRawText(), options),
                "retangulo" => JsonSerializer.Deserialize<Retangulo>(root.GetRawText(), options),
                "esfera" => JsonSerializer.Deserialize<Esfera>(root.GetRawText(), options),
                _=> throw new JsonException($"Tipo '{tipo}' não suportado.")
            };
         }

        public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, value.GetType(), options);
        }
    }
}