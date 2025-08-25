namespace Mastermind;

public static class Program
{
	public static void Main()
	{
		Game game = new Game();
		List<int> userGuess = new List<int>();

		foreach (int correctNumber in game.CorrectNumbers)
		{
			Console.WriteLine(correctNumber);
		}

		Console.ReadLine();

		while (true)
		{
			if (!game.TryGetUserInput(out userGuess, out string error))
			{
				Console.WriteLine($"Ett fel hände med meddelandet: {error}");
				Console.ReadLine();
				continue;
			}

			if (game.IsCorrectAnswer(userGuess))
			{
				Console.WriteLine("Du gissade rätt ordning!");
				return;
			}

			List<AnswerDisplay> answers = game.GetAnswerDisplay(userGuess);

			game.DisplayAnswer(answers);

			Console.ReadLine();
			Console.Clear();
		}
	}
}
