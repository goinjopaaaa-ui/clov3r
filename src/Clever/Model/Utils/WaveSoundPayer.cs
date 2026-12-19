using System;
using System.Media;
using System.Windows;
using Clever.CommonData;

namespace Clever.Model.Utils;

internal class WaveSoundPayer
{
	private SoundPlayer player = new SoundPlayer();

	internal void Play(string name)
	{
		try
		{
			string uriString = "pack://application:,,,/Resources/Media/wav/" + name + ".wav";
			player.Stream = Application.GetResourceStream(new Uri(uriString)).Stream;
			player.Play();
		}
		catch (Exception ex)
		{
			Status.Clear();
			Status.Add(ex.Message);
		}
	}
}
