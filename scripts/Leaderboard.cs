using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Leaderboard : Node
{
	private const string SavePath = "user://leaderboard.save";
	private List<LeaderboardEntry> entries = new();

	private RichTextLabel leaderboardLabel;

	public override void _Ready()
	{
		// Pastikan node RichTextLabel bernama "LeaderboardLabel"
		leaderboardLabel = GetNode<RichTextLabel>("LeaderboardLabel");

		LoadLeaderboard();
		DisplayLeaderboard();
	}

	public void AddEntry(string name, int score, float time)
	{
		entries.Add(new LeaderboardEntry(name, score, time));

		// Urut berdasarkan: poin tertinggi, lalu waktu tercepat
		entries = entries
			.OrderByDescending(e => e.Score)
			.ThenBy(e => e.Time)
			.ToList();

		SaveLeaderboard();
		DisplayLeaderboard();
	}

	private void DisplayLeaderboard()
	{
		leaderboardLabel.Text = "[b]Leaderboard[/b]\n\n";

		for (int i = 0; i < entries.Count && i < 10; i++)
		{
			var e = entries[i];
			string timeFormatted = TimeSpan.FromSeconds(e.Time).ToString(@"hh\:mm\:ss");
			leaderboardLabel.AppendText($"{i + 1}. {e.Name} - {e.Score} pts - {timeFormatted}\n");
		}
	}

	private void SaveLeaderboard()
	{
		using var file = Godot.FileAccess.Open(SavePath, Godot.FileAccess.ModeFlags.Write);
		foreach (var e in entries)
		{
			file.StoreLine($"{e.Name};{e.Score};{e.Time}");
		}
	}

	private void LoadLeaderboard()
	{
		if (!Godot.FileAccess.FileExists(SavePath))
			return;

		using var file = Godot.FileAccess.Open(SavePath, Godot.FileAccess.ModeFlags.Read);
		while (!file.EofReached())
		{
			string line = file.GetLine();
			var parts = line.Split(";");
			if (parts.Length == 3)
			{
				string name = parts[0];
				int score = int.Parse(parts[1]);
				float time = float.Parse(parts[2]);
				entries.Add(new LeaderboardEntry(name, score, time));
			}
		}
	}
}

public class LeaderboardEntry
{
	public string Name;
	public int Score;
	public float Time;

	public LeaderboardEntry(string name, int score, float time)
	{
		Name = name;
		Score = score;
		Time = time;
	}
}
