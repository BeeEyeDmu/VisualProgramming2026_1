class Rectangle
{
  private int width, height;
  public Rectangle(int w, int h) { this.width = w;  this.height = h; }
  public int GetArea()   {    return width * height;  }
  public int GetPerimeter()  {    return 2*(width + height);  }
}
class Program
{
  static void Main(string[] args)
  {
    Rectangle r = new Rectangle(10, 20);

    int area = r.GetArea();
    int peri = r.GetPerimeter();

    Console.WriteLine("면적 : {0}\n둘레 : {1}\n", area, peri);
    Console.WriteLine($"면적 : {area}\n둘레 : {peri}\n");
  }
}

