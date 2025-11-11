namespace LOGIC
{
    public class Book : IComparable<Book>
    {
        public int SerialNumber { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public double PricePerCopy { get; set; }
        public int CopiesCount { get; set; }

        public Book(int serial, string title, int year, double price, int copies)
        {
            SerialNumber = serial;
            Title = title;
            Year = year;
            PricePerCopy = price;
            CopiesCount = copies;
        }

        public void IncreasePrice(double percent)
        {
            PricePerCopy += PricePerCopy * (percent / 100);
        }

        public double TotalCost()
        {
            return PricePerCopy * CopiesCount;
        }
  
        public void PrintInfo()
        {
            Console.WriteLine(
                $"Book: SN={SerialNumber}, Title={Title}, Year={Year}, " +
                $"Price={PricePerCopy}, Copies={CopiesCount}, Total={TotalCost()}"
            );
        }

        public override string ToString()
        {
            return $"Book: SN={SerialNumber}, Title={Title}, Year={Year}, " +
                   $"Price={PricePerCopy}, Copies={CopiesCount}, Total={TotalCost()}";
        }
 
        public int CompareTo(Book other)
        {
            if (other == null) return 1;
            return this.TotalCost().CompareTo(other.TotalCost());
        }
    }
}
