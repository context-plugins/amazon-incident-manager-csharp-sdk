using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record RecurrenceSettings
{
    /// <summary>
    /// Information about on-call rotations that recur monthly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonthlySettings")]
    public IReadOnlyList<MonthlySetting>? MonthlySettings { get; init; }

    /// <summary>
    /// Information about on-call rotations that recur weekly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WeeklySettings")]
    public IReadOnlyList<WeeklySetting>? WeeklySettings { get; init; }

    /// <summary>
    /// Information about on-call rotations that recur daily.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DailySettings")]
    public IReadOnlyList<HandOffTime>? DailySettings { get; init; }

    /// <summary>
    /// The number of contacts, or shift team members designated to be on call concurrently during a shift. For example, in an on-call schedule that contains ten contacts, a value of 2 designates that two of them are on call at any given time.
    /// </summary>
    [JsonPropertyName("NumberOfOnCalls")]
    public required int NumberOfOnCalls { get; init; }

    /// <summary>
    /// Information about the days of the week that the on-call rotation coverage includes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShiftCoverages")]
    public IReadOnlyDictionary<string, JsonElement>? ShiftCoverages
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The number of days, weeks, or months a single rotation lasts.
    /// </summary>
    [JsonPropertyName("RecurrenceMultiplier")]
    public required int RecurrenceMultiplier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecurrenceSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MonthlySettings.ValueEquals(other.MonthlySettings)
            && WeeklySettings.ValueEquals(other.WeeklySettings)
            && DailySettings.ValueEquals(other.DailySettings)
            && NumberOfOnCalls.ValueEquals(other.NumberOfOnCalls)
            && ShiftCoverages.ValueEquals(other.ShiftCoverages)
            && RecurrenceMultiplier.ValueEquals(other.RecurrenceMultiplier)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MonthlySettings);
        hash.AddValue(WeeklySettings);
        hash.AddValue(DailySettings);
        hash.AddValue(NumberOfOnCalls);
        hash.AddValue(ShiftCoverages);
        hash.AddValue(RecurrenceMultiplier);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
