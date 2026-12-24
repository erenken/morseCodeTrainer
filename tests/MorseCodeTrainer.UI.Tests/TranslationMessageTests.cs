// Copyright © 2026 myNOC LLC. All rights reserved.
using MorseCodeTrainer.Core;
using MorseCodeTrainer.UI.Services;

namespace MorseCodeTrainer.UI.Tests;

[TestClass]
public sealed class TranslationMessageTests
{
	private readonly MorseCodec _codec = new();

	[TestMethod]
	public void SwitchingFromTextToMorsePreparesTheMessageFieldForDecoding()
	{
		var message = TranslationMessage.ForDirection(_codec, "HELLO WORLD", "decode");

		Assert.AreEqual(".... . .-.. .-.. --- / .-- --- .-. .-.. -..", message);
		Assert.AreEqual("HELLO WORLD", _codec.Decode(message));
	}

	[TestMethod]
	public void SwitchingFromMorseToTextPreparesTheMessageFieldForEncoding()
	{
		var message = TranslationMessage.ForDirection(_codec, ".... . .-.. .-.. ---", "encode");

		Assert.AreEqual("HELLO", message);
		Assert.AreEqual(".... . .-.. .-.. ---", _codec.Encode(message));
	}

	[TestMethod]
	public void InvalidDirectionIsRejected()
	{
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => TranslationMessage.ForDirection(_codec, "HELLO", "unknown"));
	}
}
