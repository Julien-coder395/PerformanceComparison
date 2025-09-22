using System.Diagnostics;

class Program
{
	static int valuesNumber = 200_000_000;

	static void Main()
	{
		SetConsole();
		DisplayTitle();
		DisplayHeader();

		decimal start = 0.00m;
		decimal step = 0.01m;

		List<decimal> numbers;

		// Méthode 1 : LINQ
		MeasureTime("LINQ", () =>
		{
			numbers = [.. Enumerable
				.Range(0, valuesNumber)
				.Select(i => start + i * step)];
			return numbers;
		});

		// Méthode 2 : Boucle classique
		MeasureTime("Boucle classique", () =>
		{
			numbers = new List<decimal>(valuesNumber);
			decimal valeur = start;
			for (int i = 0; i < valuesNumber; i++)
			{
				numbers.Add(valeur);
				valeur += step;
			}
			return numbers;
		});

		// Méthode 3 : Boucle avec centièmes / 100m
		MeasureTime("Boucle avec centièmes", () =>
		{
			numbers = new List<decimal>(valuesNumber);
			for (long i = 0; i < valuesNumber; i++)
			{
				numbers.Add((start + i) / 100m);
			}
			return numbers;
		});

		Console.ReadLine();
	}

	static List<decimal> MeasureTime(string description, Func<List<decimal>> action)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		List<decimal> result = action();
		stopwatch.Stop();

		Console.WriteLine($"{description,-30} | {result.Count,20:N0} | {stopwatch.Elapsed.TotalSeconds,16:N2} | {result.Min(),7} | {result.Max(),7}");
		result.Clear();

		return result;
	}

	static void DisplayTitle()
	{
		string title = $"C# – Comparaison des performances : génération d’une liste de {valuesNumber:N0} de nombres décimaux";
		string border = new('=', title.Length + 4);

		Console.WriteLine(border);
		Console.WriteLine($"= {title} =");
		Console.WriteLine(border);
		Console.WriteLine();
	}

	static void DisplayHeader()
	{
		Console.WriteLine($"{"Description",-30} | {"Valeurs générées",20} | {"Temps (secondes)",10} | {"Min",7} | {"Max", 7 }");
		Console.WriteLine(new string('-', 96));
	}

	static void SetConsole()
	{
		Console.Clear();
		Console.ForegroundColor = ConsoleColor.Cyan;
		Console.BackgroundColor = ConsoleColor.Black;
	}
}