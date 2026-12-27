using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RentACarAPI.Helpers
{
    public class DateOnlyJsonConverter : JsonConverter<DateOnly>
    {
        private const string OutputFormat = "dd.MM.yyyy";
        private static readonly string[] AcceptedFormats =
        {
            "dd.MM.yyyy",
            "d.M.yyyy",
            "dd/MM/yyyy",
            "d/M/yyyy",
            "yyyy-MM-dd"
        };

        public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? value = reader.GetString()?.Trim();
            if (string.IsNullOrEmpty(value))
                throw new JsonException("Tarih alanı boş olamaz. Beklenen format: gg.aa.yyyy (örn: 15.05.1995).");

            if (DateOnly.TryParseExact(value, AcceptedFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                return date;

            if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dateTime))
                return DateOnly.FromDateTime(dateTime);

            throw new JsonException($"Geçersiz tarih formatı: '{value}'. Beklenen format: gg.aa.yyyy (örn: 15.05.1995).");
        }

        public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(OutputFormat, CultureInfo.InvariantCulture));
        }
    }

    public class NullableDateOnlyJsonConverter : JsonConverter<DateOnly?>
    {
        private readonly DateOnlyJsonConverter _inner = new();

        public override DateOnly? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            string? value = reader.GetString();
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return _inner.Read(ref reader, typeof(DateOnly), options);
        }

        public override void Write(Utf8JsonWriter writer, DateOnly? value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            _inner.Write(writer, value.Value, options);
        }
    }

    public class DateTimeShortJsonConverter : JsonConverter<DateTime>
    {
        private const string OutputFormat = "dd.MM.yyyy HH:mm";

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? value = reader.GetString()?.Trim();
            if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                return dt;

            throw new JsonException($"Geçersiz tarih/saat formatı: '{value}'.");
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(OutputFormat, CultureInfo.InvariantCulture));
        }
    }
}
