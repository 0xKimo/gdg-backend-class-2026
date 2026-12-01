namespace ClassWall.Core;

/// <summary>
/// The contract every student fulfils. You write ONE class that implements this interface,
/// in ONE file: Students/&lt;YourGitHubUsername&gt;.cs  (copy Students/_Template.cs).
///
/// Rules of the game (the automatic tests and the website use exactly these rules):
///  - Do not change this file. Do not touch any other file.
///  - Do not use files, the network, Console, threads or "while (true)". Plain C# only.
///  - Never return null. Never throw an exception (except in the template, until you replace it).
/// </summary>
public interface IStudent
{
    // ------------------------------------------------------------------
    // Profile: shown on your box on the wall and at the top of your page
    // ------------------------------------------------------------------

    /// <summary>Your display name, for example "Ada Lovelace". Not empty, at most 50 characters.</summary>
    string Name { get; }

    /// <summary>
    /// Your GitHub username, exactly as on GitHub (capital letters do not matter).
    /// It must match your class name and file name: username "ada-l" -> class "Ada_l" in Ada_l.cs
    /// (a hyphen becomes an underscore; start the class name with a capital letter;
    /// if the username starts with a digit, put a U in front: "9lives" -> "U9lives").
    /// </summary>
    string GitHubUsername { get; }

    /// <summary>A short line about you. Not empty, at most 140 characters.</summary>
    string Bio { get; }

    // ------------------------------------------------------------------
    // Session 2: strings, if / else
    // ------------------------------------------------------------------

    /// <summary>
    /// Greet a visitor. Be creative! The tests only check that the result is not empty.
    /// Example: Greet("Sam") could return "Hello Sam, welcome to my page!"
    /// </summary>
    string Greet(string visitorName);

    /// <summary>
    /// Turn a score into a letter grade.
    ///   90 to 100 -> "A"
    ///   80 to 89  -> "B"
    ///   70 to 79  -> "C"
    ///   50 to 69  -> "D"
    ///   0 to 49   -> "F"
    ///   below 0 or above 100 -> "Invalid"
    /// Examples: GradeFor(95) = "A", GradeFor(50) = "D", GradeFor(49) = "F", GradeFor(101) = "Invalid".
    /// </summary>
    string GradeFor(int score);

    // ------------------------------------------------------------------
    // Session 3: loops, strings, collections
    // ------------------------------------------------------------------

    /// <summary>
    /// Count from 1 up to n (including n) and join the items with a comma and a space.
    /// A number divisible by 3 becomes "Fizz", divisible by 5 becomes "Buzz",
    /// divisible by both (3 and 5) becomes "FizzBuzz". Every other number stays as it is.
    /// If n is 0 or negative, return an empty string "".
    /// Examples: FizzBuzz(5) = "1, 2, Fizz, 4, Buzz"   FizzBuzz(1) = "1"   FizzBuzz(0) = ""
    /// (no comma at the end!)
    /// </summary>
    string FizzBuzz(int n);

    /// <summary>
    /// Count the vowels in the text. The vowels are a, e, i, o, u, upper or lower case.
    /// "y" is NOT a vowel. Everything else (spaces, digits, punctuation) is ignored.
    /// Examples: CountVowels("Hello World") = 3   CountVowels("AEIOU") = 5   CountVowels("") = 0
    /// </summary>
    int CountVowels(string text);

    /// <summary>
    /// Count how many times each word appears in the text.
    ///  - Words are lower-cased: "The" and "the" are the same word, stored as "the".
    ///  - Words are separated by whitespace (one or many spaces, tabs, new lines).
    ///  - Punctuation marks (anything char.IsPunctuation says is punctuation, like . , ! ? ; : ' - ")
    ///    are removed first, so "Hello," becomes "hello" and "don't" becomes "dont".
    ///  - Words that end up empty are ignored. Empty text gives an empty dictionary.
    /// Example: WordCount("The cat and the hat.") = { "the": 2, "cat": 1, "and": 1, "hat": 1 }
    /// </summary>
    Dictionary<string, int> WordCount(string text);

    // ------------------------------------------------------------------
    // Session 4: LINQ
    // ------------------------------------------------------------------

    /// <summary>
    /// Return only the even numbers, smallest first (ascending). Keep duplicates.
    /// Negative numbers and 0 count too (0 and -4 are even). Do not change the list you receive.
    /// If there are no even numbers, or the list is empty, return an empty list (never null).
    /// Example: EvenSorted([5, 2, 8, 1, 4, 2]) = [2, 2, 4, 8]
    /// </summary>
    List<int> EvenSorted(List<int> numbers);
}
