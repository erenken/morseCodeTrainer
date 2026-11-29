// Copyright © 2026 myNOC LLC. All rights reserved.
using MorseCodeTrainer.Core;

namespace MorseCodeTrainer.UI.Services;

public static class TranslationMessage
{
	public static string ForDirection(IMorseCodec codec, string message, string direction) => direction switch
	{
		"decode" => codec.Encode(message),
		"encode" => codec.Decode(message),
		_ => throw new ArgumentOutOfRangeException(nameof(direction))
	};
}
