// Copyright © 2026 myNOC LLC. All rights reserved.
using AVFoundation;
using MorseCodeTrainer.UI.Services;

namespace MorseCodeTrainer.Maui;

/// <summary>Configures iOS playback so training tones remain audible in Silent mode.</summary>
public sealed class IosPlaybackAudioSession : INativePlaybackAudioSession
{
	public void PrepareForPlayback()
	{
		var session = AVAudioSession.SharedInstance();
		session.SetCategory(AVAudioSessionCategory.Playback, AVAudioSessionCategoryOptions.MixWithOthers, out var categoryError);
		if (categoryError is not null) throw new InvalidOperationException($"Unable to configure audio playback: {categoryError.LocalizedDescription}");
		session.SetActive(true, out var activeError);
		if (activeError is not null) throw new InvalidOperationException($"Unable to activate audio playback: {activeError.LocalizedDescription}");
	}
}
