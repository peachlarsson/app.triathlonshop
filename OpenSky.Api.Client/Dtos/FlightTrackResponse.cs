using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenSky.Api.Client.Dtos;

public class TrackResponse
{
    public required string Icao24 { get; set; }
    public required string Callsign { get; set; }
    [JsonConverter(typeof(UnixTimeJsonConverter))]
    public required long StartTime { get; set; }
    [JsonConverter(typeof(UnixTimeJsonConverter))]
    public required long EndTime { get; set; }
    public required List<PathResponse> Path { get; set; }

    //[JsonIgnore]
    //public DateTimeOffset StartTimeAsDateTimeOffset => DateTimeOffset.FromUnixTimeSeconds(StartTime);
    //[JsonIgnore]
    //public DateTimeOffset EndTimeAsDateTimeOffset => DateTimeOffset.FromUnixTimeSeconds(EndTime);
}

public class UnixTimeJsonConverter : JsonConverter<long>
{
    public override long Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number && reader.TryGetDecimal(out var value) &&
            value == decimal.Truncate(value) && value >= long.MinValue && value <= long.MaxValue)
        {
            return decimal.ToInt64(value);
        }

        throw new JsonException("A track timestamp must be an integral 64-bit number.");
    }

    public override void Write(Utf8JsonWriter writer, long value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(value);
}

[JsonConverter(typeof(PathResponseJsonConverter))]
public class PathResponse
{
    public long Time { get; set; }

    //[JsonIgnore]
    //public DateTimeOffset TimeAsDateTimeOffset => DateTimeOffset.FromUnixTimeSeconds(Time);

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int Altitude { get; set; }
    public int Heading { get; set; }
    public bool OnGround { get; set; }
}

public class PathResponseJsonConverter : JsonConverter<PathResponse>
{
    public override PathResponse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var values = document.RootElement;

        if (values.ValueKind != JsonValueKind.Array || values.GetArrayLength() != 6)
        {
            throw new JsonException("A track path point must be an array of six values.");
        }

        return new PathResponse
        {
            Time = values[0].GetInt64(),
            Latitude = values[1].GetDouble(),
            Longitude = values[2].GetDouble(),
            Altitude = values[3].ValueKind == JsonValueKind.Null ? 0 : values[3].GetInt32(),
            Heading = values[4].ValueKind == JsonValueKind.Null ? 0 : values[4].GetInt32(),
            OnGround = values[5].GetBoolean()
        };
    }

    public override void Write(Utf8JsonWriter writer, PathResponse value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        writer.WriteNumberValue(value.Time);
        writer.WriteNumberValue(value.Latitude);
        writer.WriteNumberValue(value.Longitude);

        if (value.Altitude is int baroAltitude)
        {
            writer.WriteNumberValue(baroAltitude);
        }
        else
        {
            writer.WriteNullValue();
        }

        if (value.Heading is int heading)
        {
            writer.WriteNumberValue(heading);
        }
        else
        {
            writer.WriteNullValue();
        }

        writer.WriteBooleanValue(value.OnGround);
        writer.WriteEndArray();
    }
}