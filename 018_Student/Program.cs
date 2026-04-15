namespace _018_Student
{
  class Student
  {
    private string? name;
    private int age;
    private string? major;

    public Student(string name, int age, string major)  // 생성자
    {
      this.name = name;
      this.age = age;
      this.major = major;
    }

    public void DisplayInfo()
    {      
      Console.WriteLine("이름 : {0}\n나이 : {1}\n전공 : {2}",
        this.name, this.age, this.major);
      Console.WriteLine($"이름 : {this.name}\n" +
        $"나이 : {this.age}\n" +
        $"전공 : {this.major}");
      string s = string.Format("이름 : {0}\n나이 : {1}\n전공 : {2}",
        this.name, this.age, this.major);
      string t = string.Format($"이름 : {this.name}\n" +
        $"나이 : {this.age}\n" +
        $"전공 : {this.major}");
      Console.WriteLine(s);
      Console.WriteLine(t);
    }
  }

  internal class Program
  {
    static void Main(string[] args)
    {
      Student s = new Student("강병익", 21, "의료IT공학");
      s.DisplayInfo();
    }
  }
}
