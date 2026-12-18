using System.Text.Json.Serialization;

namespace YingLong.Shell.Models;

internal sealed class AutoRepairStep
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = string.Empty;

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	[JsonPropertyName("ok")]
	public bool Ok { get; set; }

	[JsonPropertyName("message")]
	public string Message { get; set; } = string.Empty;
}