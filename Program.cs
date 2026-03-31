class pemrosesData
{
    public T DapatkanNilaiTerbesar<T>(T t1, T t2, T t3)
    {
        dynamic terbesar = t1;
        dynamic d2 = t2;
        dynamic d3 = t3;

        if (d2 > terbesar)
            {
                terbesar = d2;
            }
            if (d3 > terbesar)
            {
                terbesar = d3;
            }
        return terbesar;
    }
}
public class Program
{
    public static void Main(string[] args)
    {
        pemrosesData pemroses = new pemrosesData();

        double hasil = pemroses.DapatkanNilaiTerbesar<double>(10, 30, 22);
        Console.WriteLine("Nilai terbesar adalah: " + hasil);
    }
}