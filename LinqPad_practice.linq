<Query Kind="Program">
  <Namespace>System.Text.Json</Namespace>
</Query>

using System.Text.Json;

void Main()
{
	string path = @"../data/results_2010.json";

	List<FootballGame> games = ReadFromFileJson(path);

	int test_count = games.Count;
	$"Test value = {test_count}.".Dump(); // 13049

	Query1(games);
	Query2(games);
	Query3(games);
	Query4(games);
	Query5(games);
	Query6(games);
	Query7(games);
	Query8(games);
	Query9(games);
	Query10(games);
	Query11(games);
	Query12(games);
	Query13(games);
	Query14(games);
	Query15(games);
}

static List<FootballGame> ReadFromFileJson(string path)
{
	var options = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	using var reader = new StreamReader(path);
	string jsondata = reader.ReadToEnd();

	return JsonSerializer.Deserialize<List<FootballGame>>(jsondata, options)
		?? new List<FootballGame>();
}

// Запит 1: Вивести всі матчі, які відбулися в Україні у 2012 році.
static void Query1(List<FootballGame> games)
{
	var selectedGames = games
		.Where(g => g.date.Year == 2012 && g.country == "Ukraine")
		.Select(g => new
		{
			Date = g.date.ToString("dd.MM.yyyy"),
			Home_team = g.home_team,
			Away_team = g.away_team,
			Score = $"{g.home_score} - {g.away_score}",
			Country = g.country
		});

	"======================== QUERY 1 ========================".Dump();
	selectedGames.Dump();
}

// Запит 2: Вивести Friendly матчі збірної Італії, які вона провела з 2020 року.
static void Query2(List<FootballGame> games)
{
	var selectedGames = games
		.Where(g => g.tournament == "Friendly"
			&& (g.home_team == "Italy" || g.away_team == "Italy")
			&& g.date.Year >= 2020)
		.Select(g => new
		{
			Date = g.date.ToString("dd.MM.yyyy"),
			Home_team = g.home_team,
			Away_team = g.away_team,
			Score = $"{g.home_score} - {g.away_score}",
			Country = g.country
		});

	"======================== QUERY 2 ========================".Dump();
	selectedGames.Dump();
}

// Запит 3: Вивести всі домашні матчі збірної Франції за 2021 рік, де вона зіграла у нічию.
static void Query3(List<FootballGame> games)
{
	var selectedGames = games
		.Where(g => g.date.Year == 2021
			&& g.home_team == "France"
			&& g.country == "France"
			&& g.home_score == g.away_score)
		.Select(g => new
		{
			Date = g.date.ToString("dd.MM.yyyy"),
			Home_team = g.home_team,
			Away_team = g.away_team,
			Score = $"{g.home_score} - {g.away_score}",
			Country = g.country
		});

	"======================== QUERY 3 ========================".Dump();
	selectedGames.Dump();
}

// Запит 4: Вивести всі матчі збірної Германії з 2018 року по 2020 рік (включно), в яких вона на виїзді програла.
static void Query4(List<FootballGame> games)
{
	var selectedGames = games
		.Where(g => g.date.Year >= 2018 && g.date.Year <= 2020
			&& g.away_team == "Germany"
			&& g.away_score < g.home_score)
		.Select(g => new
		{
			Date = g.date.ToString("dd.MM.yyyy"),
			Home_team = g.home_team,
			Away_team = g.away_team,
			Score = $"{g.home_score} - {g.away_score}",
			Country = g.country
		});

	"======================== QUERY 4 ========================".Dump();
	selectedGames.Dump();
}

// Запит 5: Вивести всі кваліфікаційні матчі (UEFA Euro qualification), які відбулися у Києві чи у Харкові, а також за умови перемоги української збірної.
static void Query5(List<FootballGame> games)
{
	var selectedGames = games
		.Where(g => g.tournament == "UEFA Euro qualification"
			&& (g.city == "Kyiv" || g.city == "Kharkiv")
			&& ((g.home_team == "Ukraine" && g.home_score > g.away_score)
				|| (g.away_team == "Ukraine" && g.away_score > g.home_score)))
		.Select(g => new
		{
			Date = g.date.ToString("dd.MM.yyyy"),
			Home_team = g.home_team,
			Away_team = g.away_team,
			Score = $"{g.home_score} - {g.away_score}",
			City = g.city,
			Country = g.country
		});

	"======================== QUERY 5 ========================".Dump();
	selectedGames.Dump();
}

// Запит 6: Вивести всі матчі останнього чемпіоната світу з футболу (FIFA World Cup), починаючи з чвертьфіналів (останні 8 матчів), у зворотній послідовності.
static void Query6(List<FootballGame> games)
{
	var selectedGames = games
		.Where(g => g.tournament == "FIFA World Cup")
		.TakeLast(8)
		.Reverse()
		.Select(g => new
		{
			Date = g.date.ToString("dd.MM.yyyy"),
			Home_team = g.home_team,
			Away_team = g.away_team,
			Score = $"{g.home_score} - {g.away_score}",
			Country = g.country
		});

	"======================== QUERY 6 ========================".Dump();
	selectedGames.Dump();
}

// Запит 7: Вивести перший матч у 2023 році, в якому збірна України виграла.
static void Query7(List<FootballGame> games)
{
	var g = games
		.Where(game => game.date.Year == 2023
			&& ((game.home_team == "Ukraine" && game.home_score > game.away_score)
				|| (game.away_team == "Ukraine" && game.away_score > game.home_score)))
		.FirstOrDefault();

	"======================== QUERY 7 ========================".Dump();
	if (g != null)
	{
		new
		{
			Date = g.date.ToString("dd.MM.yyyy"),
			Home_team = g.home_team,
			Away_team = g.away_team,
			Score = $"{g.home_score} - {g.away_score}",
			Country = g.country
		}.Dump();
	}
}

// Запит 8: Перетворити всі матчі Євро-2012 (UEFA Euro), які відбулися в Україні.
static void Query8(List<FootballGame> games)
{
	var selectedGames = games
		.Where(g => g.tournament == "UEFA Euro"
			&& g.country == "Ukraine"
			&& g.date.Year == 2012)
		.Select(g => new
		{
			MatchYear = g.date.Year,
			Team1 = g.home_team,
			Team2 = g.away_team,
			Goals = g.home_score + g.away_score
		});

	"======================== QUERY 8 ========================".Dump();
	selectedGames.Dump();
}

// Запит 9: Перетворити всі матчі UEFA Nations League у 2023 році.
static void Query9(List<FootballGame> games)
{
	var selectedGames = games
		.Where(g => g.tournament == "UEFA Nations League"
			&& g.date.Year == 2023)
		.Select(g => new
		{
			MatchYear = g.date.Year,
			Game = $"{g.home_team} - {g.away_team}",
			Result = g.home_score > g.away_score ? "Win"
				: g.home_score < g.away_score ? "Loss" : "Draw"
		});

	"======================== QUERY 9 ========================".Dump();
	selectedGames.Dump();
}

// Запит 10: Вивести з 5-го по 10-тий (включно) матчі Gold Cup, які відбулися у липні 2023 р.
static void Query10(List<FootballGame> games)
{
	var selectedGames = games
		.Where(g => g.tournament == "Gold Cup"
			&& g.date.Year == 2023
			&& g.date.Month == 7)
		.Skip(4)
		.Take(6)
		.Select(g => new
		{
			Date = g.date.ToString("dd.MM.yyyy"),
			Home_team = g.home_team,
			Away_team = g.away_team,
			Score = $"{g.home_score} - {g.away_score}",
			Country = g.country
		});

	"======================== QUERY 10 ========================".Dump();
	selectedGames.Dump();
}

// Запит 11: Вивести 10 країн (без повторів) з сортуванням від A до Z, в яких проводилися матчі у 2020 році.
static void Query11(List<FootballGame> games)
{
	var selectedGames = games
		.Where(g => g.date.Year == 2020)
		.Select(g => g.country)
		.Distinct()
		.OrderBy(c => c)
		.Take(10);

	"======================== QUERY 11 ========================".Dump();
	selectedGames.Dump();
}

// Запит 12: Вивести назви турнірів, кількість ігор яких з 2022 року більша за 200, за спаданням.
static void Query12(List<FootballGame> games)
{
	var selectedGames = games
		.Where(g => g.date.Year >= 2022)
		.GroupBy(g => g.tournament)
		.Select(group => new
		{
			Tournament = group.Key,
			Count = group.Count()
		})
		.Where(t => t.Count > 200)
		.OrderByDescending(t => t.Count);

	"======================== QUERY 12 ========================".Dump();
	selectedGames.Dump();
}

// Запит 13: Вивести ТОП-3 найпопулярніші країни для проведення матчів на нейтральному полі.
static void Query13(List<FootballGame> games)
{
	var selectedGames = games
		.Where(g => g.neutral)
		.GroupBy(g => g.country)
		.Select(group => new
		{
			Country = group.Key,
			Count = group.Count()
		})
		.OrderByDescending(g => g.Count)
		.Take(3);

	"======================== QUERY 13 ========================".Dump();
	selectedGames.Dump();
}

// Запит 14: Вивести ТОП-5 турнірів за середньою результативністю.
static void Query14(List<FootballGame> games)
{
	var selectedGames = games
		.GroupBy(g => g.tournament)
		.Select(group => new
		{
			Tournament = group.Key,
			AvgGoals = Math.Round(group.Average(g => g.home_score + g.away_score), 2)
		})
		.OrderByDescending(g => g.AvgGoals)
		.Take(5);

	"======================== QUERY 14 ========================".Dump();
	selectedGames.Dump();
}

// Запит 15: Вивести команди, відсортовані за алфавітом, які за весь час зіграли всього 1 гру.
static void Query15(List<FootballGame> games)
{
	var selectedGames = games
		.Select(g => g.home_team)
		.Concat(games.Select(g => g.away_team))
		.Distinct()
		.Where(team => games.Count(g => g.home_team == team || g.away_team == team) == 1)
		.Select(team => new
		{
			Team = team,
			Count = 1
		})
		.OrderBy(x => x.Team);

	"======================== QUERY 15 ========================".Dump();
	selectedGames.Dump();
}

public class FootballGame
{
	public DateTime date { get; set; }
	public string home_team { get; set; } = string.Empty;
	public string away_team { get; set; } = string.Empty;
	public int home_score { get; set; }
	public int away_score { get; set; }
	public string tournament { get; set; } = string.Empty;
	public string city { get; set; } = string.Empty;
	public string country { get; set; } = string.Empty;
	public bool neutral { get; set; }
}
