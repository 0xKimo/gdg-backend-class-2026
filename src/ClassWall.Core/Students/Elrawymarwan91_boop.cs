// ============================================================================
//  YOUR FILE. Copy this file, do not edit the template itself.
//
//  1. Copy it to  Students/<YourGitHubUsername>.cs   (capital first letter, hyphen -> underscore)
//       example: username "ada-l"  ->  Students/Ada_l.cs   (digit first? put a U in front: U9lives.cs)
//  2. Change the class name below from  _Template  to the same name as your file (without .cs).
//       SKIP THIS AND THE BUILD FAILS ("already contains a definition for '_Template'").
//  3. Fill in Name, GitHubUsername and Bio (that is the first part of the lab).
//  4. At home: replace every "throw new NotImplementedException();" with real code.
//
//  Already imported for you: System, System.Collections.Generic.
//  Not allowed: files, network, Console, threads, "while (true)" (CI will reject your PR).
//  Classes whose name starts with "_" are ignored by the wall and by the tests: that is why
//  this template does not appear on the wall.
// ============================================================================
namespace ClassWall.Core.Students;

public class Elrawymarwan91_boop : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Marwan Elrawy";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "elrawymarwan91-boop";  // your GitHub username, for example "ada-l"
    public string   Bio => "I Study Backend , AI , Machine Learning";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {

        return $" Hello {visitorName} Welcome To My Code And The First Github";
    }
    public string GradeFor(int score)
    {
        if (score > 100 || score < 0 ){
            return ("Invalid");
        }
        else if (score >= 90 && score <= 100){
            return("A");
        }
        else if (score >= 80 && score <= 89){
            return("B");
        }
        else if (score >= 70 && score <= 79){
            return("C");
        }
        else if (score >= 50 && score <= 69){
            return("D");
        }
        else {
            return("F");
        }
    }

    public string FizzBuzz(int n)
    {
        var items = new List <string>();
        for (int i = 1 ; i <= n ; i++){
            if (i % 15 == 0){
                items.Add("FizzBuzz");
            }
            else if (i % 3 == 0){
                items.Add("Fizz");
            }
            else if (i % 5 == 0){
                items.Add("Buzz");
            }
            else{
                items.Add(i.ToString());
            }
        }
        return (string.Join(", " , items));
    }

    public int CountVowels(string text)
    {
        int count = 0;
        string name = text.ToLower();
        foreach (char letter in name){
            if (letter == 'a' || letter == 'o' || letter == 'i' || letter == 'u' || letter == 'e'){
                count++;
            }
        }
        return(count);
    }

    public Dictionary<string, int> WordCount(string text)
    {
        var cleaned = "";
        foreach (var c in text.ToLower())
        {
            if (!char.IsPunctuation(c))
            {
                cleaned += c;
            }
        }

        var counts = new Dictionary<string, int>();
        foreach (var word in cleaned.Split((char[])null, StringSplitOptions.RemoveEmptyEntries))
        {
            counts.TryGetValue(word, out var soFar);
            counts[word] = soFar + 1;
        }

        return (counts);

        
    }

    public List<int> EvenSorted(List<int> numbers)
    {
        List <int> Ev = new List <int>();
        foreach(int number in numbers){
            if (number % 2 == 0){
                Ev.Add(number);
            }
        }
            Ev.Sort();
            return(Ev);
    }
}
