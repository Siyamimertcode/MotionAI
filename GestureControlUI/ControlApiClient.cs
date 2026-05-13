using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace GestureControlUI;

internal sealed class ControlApiClient : IDisposable
{
	private readonly HttpClient _httpClient;
	private readonly JsonSerializerOptions _serializerOptions = new()
	{
		PropertyNameCaseInsensitive = true
	};

	public ControlApiClient(Uri baseAddress)
	{
		_httpClient = new HttpClient
		{
			BaseAddress = baseAddress
		};
	}

	public async Task<ControlStatus?> GetStatusAsync()
	{
		try
		{
			return await _httpClient.GetFromJsonAsync<ControlStatus>("/status", _serializerOptions).ConfigureAwait(false);
		}
		catch (HttpRequestException)
		{
			return null;
		}
	}

	public async Task SendAsync(object payload)
	{
		using HttpResponseMessage response = await _httpClient.PostAsJsonAsync("/control", payload, _serializerOptions).ConfigureAwait(false);
		response.EnsureSuccessStatusCode();
	}

	public Task SetVolumeEnabledAsync(bool enabled)
	{
		return SendAsync(new Dictionary<string, object>
		{
			["volume_enabled"] = enabled
		});
	}

	public Task SetBrightnessEnabledAsync(bool enabled)
	{
		return SendAsync(new Dictionary<string, object>
		{
			["brightness_enabled"] = enabled
		});
	}

	public Task SetMediaNextEnabledAsync(bool enabled)
	{
		return SendAsync(new Dictionary<string, object>
		{
			["media_next_enabled"] = enabled
		});
	}

	public Task SetMediaPreviousEnabledAsync(bool enabled)
	{
		return SendAsync(new Dictionary<string, object>
		{
			["media_previous_enabled"] = enabled
		});
	}

	public Task SetScreenshotEnabledAsync(bool enabled)
	{
		return SendAsync(new Dictionary<string, object>
		{
			["screenshot_enabled"] = enabled
		});
	}

	public Task SetSplitEnabledAsync(bool enabled)
	{
		return SendAsync(new Dictionary<string, object>
		{
			["split_enabled"] = enabled
		});
	}

	public Task ToggleVolumeAsync()
	{
		return SendAsync(new Dictionary<string, object>
		{
			["toggle_volume"] = true
		});
	}

	public Task ToggleBrightnessAsync()
	{
		return SendAsync(new Dictionary<string, object>
		{
			["toggle_brightness"] = true
		});
	}

	public Task RequestScreenshotAsync()
	{
		return SendAsync(new Dictionary<string, object>
		{
			["screenshot"] = true
		});
	}

	public Task RequestSplitAsync(string? bias)
	{
		var payload = new Dictionary<string, object>
		{
			["split_now"] = true
		};
		if (!string.IsNullOrWhiteSpace(bias))
		{
			payload["bias"] = bias;
		}
		return SendAsync(payload);
	}

	public Task RequestMergeAsync()
	{
		return SendAsync(new Dictionary<string, object>
		{
			["merge_now"] = true
		});
	}

	public Task SetLockDelayAsync(TimeSpan delay)
	{
		return SendAsync(new Dictionary<string, object>
		{
			["lock_delay_seconds"] = delay.TotalSeconds
		});
	}

	public void Dispose()
	{
		_httpClient.Dispose();
	}
}
