// Copyright © 2026 myNOC LLC. All rights reserved.
using AVFoundation;
using MorseCodeTrainer.UI.Services;

namespace MorseCodeTrainer.Maui;

/// <summary>Controls the rear camera LED as a Morse signal output.</summary>
public sealed class IosSignalFlashlight : INativeSignalFlashlight
{
	private bool _disposed;
	private readonly SemaphoreSlim _configurationGate = new(1, 1);
	private readonly AVCaptureDevice? _device = AVCaptureDevice.GetDefaultDevice(
		AVCaptureDeviceType.BuiltInWideAngleCamera, AVMediaTypes.Video, AVCaptureDevicePosition.Back);

	public bool IsAvailable => _device?.HasTorch == true;

	public async Task SetEnabledAsync(bool enabled)
	{
		await _configurationGate.WaitAsync();
		try
		{
			if (_disposed)
			{
				if (enabled) throw new ObjectDisposedException(nameof(IosSignalFlashlight));
				return;
			}
			if (_device is null || !_device.HasTorch)
			{
				if (enabled) throw new InvalidOperationException("This device has no camera flashlight.");
				return;
			}
			if (enabled && !_device.TorchAvailable)
				throw new InvalidOperationException("The camera flashlight is currently unavailable.");
			if (!enabled && _device.TorchMode == AVCaptureTorchMode.Off) return;
			if (!_device.LockForConfiguration(out var error))
				throw new InvalidOperationException($"Unable to configure the camera flashlight: {error?.LocalizedDescription}");
			try
			{
				if (enabled && !_device.IsTorchModeSupported(AVCaptureTorchMode.On))
					throw new InvalidOperationException("The camera flashlight cannot be enabled.");
				_device.TorchMode = enabled ? AVCaptureTorchMode.On : AVCaptureTorchMode.Off;
			}
			finally
			{
				_device.UnlockForConfiguration();
			}
		}
		finally
		{
			_configurationGate.Release();
		}
	}

	public async ValueTask DisposeAsync()
	{
		if (_disposed) return;
		try { await SetEnabledAsync(false); }
		finally
		{
			_disposed = true;
			_device?.Dispose();
		}
	}
}
