namespace Mastermind;

public class Game
{
	private readonly List<int> _correctNumbers;

	public IReadOnlyList<int> CorrectNumbers
	{
		get { return _correctNumbers; }
	}

	public Game()
	{
		_correctNumbers = new List<int>();

		// The first number is between 1 and 9 as the final number can only be between 100 and 999.
		// _correctNumbers.Add(Random.Shared.Next(1, 10));
		//
		// _correctNumbers.Add(Random.Shared.Next(0, 10));
		// _correctNumbers.Add(Random.Shared.Next(0, 10));

		_correctNumbers.Add(8);
		_correctNumbers.Add(8);
		_correctNumbers.Add(2);
	}

	public bool TryGetUserInput(out List<int> userGuess, out string error)
	{
		userGuess = new List<int>();
		error = "";

		Console.WriteLine("Skriv tre tal som uppgör ett tal mellan 100 och 999. Talen ska vara seperarde av ett komma.");
		string? userInput = Console.ReadLine();

		if (userInput == null)
		{
			error = "Kan inte skriva ingenting.";
			return false;
		}

		// We seperate all numbers in the string, then trim them to remove unecessary whitespaces.
		string[] stringNumbers = userInput.Split(',').Select(s => s.Trim(' ')).ToArray();

		foreach (string stringNumber in stringNumbers)
		{
			if (!int.TryParse(stringNumber, out int number))
			{
				error = $"Kunde inte konvertera {stringNumber} till ett heltal.";
				return false;
			}

			userGuess.Add(number);
		}

		return true;
	}

	/// <summary>
	/// Generates a list of answer displays detailing the comparison between the user's guess
	/// and the correct number sequence.
	/// Each position in the user's guess is evaluated for correctness, wrong placement, or being incorrect.
	/// </summary>
	/// <param name="userAnswer">The list of integers representing the user's guess.</param>
	/// <returns>A list of <see cref="AnswerDisplay"/> objects that indicate the correctness of each digit in the user's guess.</returns>
	public List<AnswerDisplay> GetAnswerDisplay(List<int> userAnswer)
	{
		List<AnswerDisplay> numberOrder = new List<AnswerDisplay>();
		Dictionary<int, int> frequency = new Dictionary<int, int>(_correctNumbers.Count);

		// We create a frequency map of all the correct numbers.
		for (int i = 0; i < _correctNumbers.Count; i++)
		{
			int correctNumber = _correctNumbers[i];

			if (frequency.ContainsKey(correctNumber))
			{
				frequency[correctNumber] += 1;
			}
			else
			{
				frequency.Add(correctNumber, 1);
			}
		}

		for (int i = 0; i < _correctNumbers.Count; i++)
		{
			int userGuess = userAnswer[i];

			if (userGuess == _correctNumbers[i] && frequency[userGuess] > 0)
			{
				numberOrder.Add(new AnswerDisplay(userGuess.ToString(), AnswerLevel.Correct));
				frequency[userGuess] -= 1;
			}
			else if (frequency[userGuess] > 0)
			{
				numberOrder.Add(new AnswerDisplay(userGuess.ToString(), AnswerLevel.WrongPlace));
				frequency[userGuess] -= 1;
			}
			else
			{
				numberOrder.Add(new AnswerDisplay(userGuess.ToString(), AnswerLevel.Incorrect));
			}
		}

		return numberOrder;
	}

	public bool IsCorrectAnswer(List<int> answer)
	{
		for (int i = 0; i < _correctNumbers.Count; i++)
		{
			if (_correctNumbers[i] != answer[i])
			{
				return false;
			}
		}

		return true;
	}

	public void DisplayAnswer(List<AnswerDisplay> answers)
	{
		foreach (AnswerDisplay answerDisplay in answers)
		{
			switch (answerDisplay.Level)
			{
				case AnswerLevel.Correct:
					WriteColored(ConsoleColor.Green, $"{answerDisplay.NumberString} ");
					break;
				case AnswerLevel.WrongPlace:
					WriteColored(ConsoleColor.Yellow, $"{answerDisplay.NumberString} ");
					break;
				case AnswerLevel.Incorrect:
					WriteColored(ConsoleColor.Red, $"{answerDisplay.NumberString} ");
					break;
			}
		}
	}

	/// <summary>
	/// A method only used for writing out a message with a specified foreground color.
	/// After writing out said message, it resets the consoles color.
	/// </summary>
	/// <param name="foregroundColor">The foreground color we want our message to be written in.</param>
	/// <param name="message">The message we want to write.</param>
	private void WriteColored(ConsoleColor foregroundColor, string message)
	{
		Console.ForegroundColor = foregroundColor;
		Console.Write(message);
		Console.ResetColor();
	}
}

/// <summary>
/// This struct is used for displaying an integer answer from the user
/// using an enum for the correctnes of the answer.
/// </summary>
public struct AnswerDisplay
{
	public string NumberString;
	public AnswerLevel Level;

	public AnswerDisplay(string numberString, AnswerLevel level)
	{
		NumberString = numberString;
		Level = level;
	}
}

public enum AnswerLevel
{
	Correct,
	WrongPlace,
	Incorrect
}
