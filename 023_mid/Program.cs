namespace _023_mid
{
  internal class Program
  {
    static void Main(string[] args)
    {
      // 정수 10개 배열
      // 랜덤 숫자 저장
      // 최대, 최소, 평균 계산
      int[] a = new int[10];
      Random r = new Random();

      for (int i = 0; i < 10; i++)
        a[i] = r.Next(100);

      foreach(var i in a)
        Console.WriteLine(i); 

      int min = a[0];
      int max = a[0];
      int sum = 0;

      foreach(var i in a)
      {
        if (i < min)
          min = i;
        else if (i > max)
          max = i;
        sum += i;
      }

      Console.WriteLine("min={0}, max={1}, avg={2}",
        min, max, sum/10.0);


      for(double x=-20; x<=20; x += 0.1)
      {
        double y = Math.Sin(x) / x;
      }
    }
  }
}
